#nullable enable

using DrugInteractionChecker.API.Controllers;
using DrugInteractionChecker.API.Models.DTOs;
using DrugInteractionChecker.API.Services;
using DrugInteractionChecker.Domain.Entities;
using DrugInteractionChecker.Domain.Enums;
using DrugInteractionChecker.Domain.Interfaces;
using DrugInteractionChecker.Infrastructure.Data;
using DrugInteractionChecker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace DrugInteractionChecker.API.Tests.Controllers;

public class DrugControllerTests
{
    private readonly Mock<IClaudeAiService> _claudeAiServiceMock;
    private readonly Mock<IDrugLookupService> _drugLookupServiceMock;
    private readonly Mock<IAuditService> _auditServiceMock;
    private readonly AuditRepository _auditRepository;
    private readonly InteractionScoringService _scoringService;
    private readonly Mock<ILogger<DrugController>> _loggerMock;
    private readonly AppDbContext _dbContext;

    public DrugControllerTests()
    {
        _claudeAiServiceMock = new Mock<IClaudeAiService>();
        _drugLookupServiceMock = new Mock<IDrugLookupService>();
        _auditServiceMock = new Mock<IAuditService>();
        _loggerMock = new Mock<ILogger<DrugController>>();

        // Use in-memory database for testing
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new AppDbContext(options);

        _auditRepository = new AuditRepository(_dbContext, Mock.Of<ILogger<AuditRepository>>());
        _scoringService = new InteractionScoringService(Mock.Of<ILogger<InteractionScoringService>>());
    }

    /// <summary>
    /// Tests that POST /api/drugs/check returns 200 with valid request and mocked service.
    /// </summary>
    [Fact]
    public async Task CheckInteraction_Returns200_WithValidRequest()
    {
        // Arrange
        var expectedResponse = new InteractionCheckResponse
        {
            Severity = "Severe",
            Mechanism = "Both drugs affect coagulation pathways.",
            Recommendation = "Avoid concurrent use or monitor INR closely.",
            PatientExplanation = "These medicines can increase your risk of bleeding when taken together.",
            References = new List<string> { "Lexicomp", "UpToDate" }
        };

        _claudeAiServiceMock
            .Setup(s => s.CheckInteractionAsync("Warfarin", "Aspirin"))
            .ReturnsAsync(expectedResponse);

        var controller = CreateControllerWithAuth();

        var request = new InteractionCheckRequest
        {
            Drug1 = "Warfarin",
            Drug2 = "Aspirin"
        };

        // Act
        var result = await controller.CheckInteraction(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<InteractionCheckResponseDto>(okResult.Value);
        Assert.Equal("Severe", response.Severity);
    }

    /// <summary>
    /// Tests that POST /api/drugs/check returns 400 when model state is invalid.
    /// </summary>
    [Fact]
    public async Task CheckInteraction_Returns400_WithInvalidModel()
    {
        // Arrange
        var controller = CreateControllerWithAuth();
        controller.ModelState.AddModelError("Drug1", "Drug1 is required.");

        var request = new InteractionCheckRequest
        {
            Drug1 = "",
            Drug2 = "Aspirin"
        };

        // Act
        var result = await controller.CheckInteraction(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    private DrugController CreateControllerWithAuth()
    {
        var controller = new DrugController(
            _claudeAiServiceMock.Object,
            _drugLookupServiceMock.Object,
            _auditServiceMock.Object,
            _auditRepository,
            _scoringService,
            _loggerMock.Object);

        // Set up authenticated user context
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "testpharmacist@hospital.com"),
            new(ClaimTypes.Role, "Pharmacist")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = claimsPrincipal,
                Connection = { RemoteIpAddress = System.Net.IPAddress.Parse("127.0.0.1") }
            }
        };

        return controller;
    }
}
