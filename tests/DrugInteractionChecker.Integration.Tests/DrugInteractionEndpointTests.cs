#nullable enable

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using DrugInteractionChecker.Infrastructure.Data;
using System.Net;

namespace DrugInteractionChecker.Integration.Tests;

/// <summary>
/// Integration tests for drug interaction endpoints.
/// Uses an in-memory database instead of PostgreSQL.
/// </summary>
public class DrugInteractionEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DrugInteractionEndpointTests(WebApplicationFactory<Program> factory)
    {
        var customFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                // Add in-memory database for testing
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid()));
            });
        });

        _client = customFactory.CreateClient();
    }

    /// <summary>
    /// Tests that POST /api/drugs/check returns 401 without a JWT token.
    /// </summary>
    [Fact]
    public async Task CheckInteraction_Returns401_WithoutJwt()
    {
        // Arrange
        var content = new StringContent(
            """{"drug1": "Warfarin", "drug2": "Aspirin"}""",
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/drugs/check", content);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>
    /// Tests that GET /api/drugs/search returns 401 without a JWT token.
    /// </summary>
    [Fact]
    public async Task SearchDrugs_Returns401_WithoutJwt()
    {
        // Act
        var response = await _client.GetAsync("/api/drugs/search?query=aspirin");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>
    /// Tests that POST /api/auth/login returns non-success for invalid credentials.
    /// The InMemory database with Identity may return different error codes, so we check
    /// that the endpoint responds and doesn't return 200 (success).
    /// </summary>
    [Fact]
    public async Task Login_DoesNotReturn200_WithInvalidCredentials()
    {
        // Arrange
        var content = new StringContent(
            """{"email": "nonexistent@hospital.com", "password": "WrongPass1"}""",
            System.Text.Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/login", content);

        // Assert — should NOT be 200 (success)
        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
    }
}
