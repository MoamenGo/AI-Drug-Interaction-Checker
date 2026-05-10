#nullable enable

using DrugInteractionChecker.API.Services;
using DrugInteractionChecker.Domain.Interfaces;
using DrugInteractionChecker.Infrastructure.ExternalClients;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;
using System.Text;
using System.Text.Json;

namespace DrugInteractionChecker.API.Tests.Services;

public class ClaudeAiServiceTests
{
    private readonly Mock<ILogger<ClaudeHttpClient>> _loggerMock;
    private readonly Mock<ILogger<ClaudeAiService>> _serviceLoggerMock;
    private readonly IMemoryCache _cache;
    private readonly Mock<IConfiguration> _configMock;

    public ClaudeAiServiceTests()
    {
        _loggerMock = new Mock<ILogger<ClaudeHttpClient>>();
        _serviceLoggerMock = new Mock<ILogger<ClaudeAiService>>();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _configMock = new Mock<IConfiguration>();
        _configMock.Setup(c => c["Claude:ApiKey"]).Returns("test-api-key");
    }

    /// <summary>
    /// Tests that the second call for the same drug pair returns the cached result.
    /// </summary>
    [Fact]
    public async Task CheckInteractionAsync_ReturnsCachedResult_OnSecondCall()
    {
        // Arrange — pre-populate the cache
        var drugs = new[] { "aspirin", "warfarin" };
        Array.Sort(drugs);
        var cacheKey = $"interaction:{drugs[0]}:{drugs[1]}";

        var expectedResult = new InteractionCheckResponse
        {
            Severity = "Severe",
            Mechanism = "Both inhibit platelet function.",
            Recommendation = "Avoid concurrent use.",
            PatientExplanation = "These two medicines may cause bleeding when taken together.",
            References = new List<string> { "Lexicomp" }
        };

        _cache.Set(cacheKey, expectedResult, TimeSpan.FromHours(24));

        // Create the ClaudeHttpClient — it should hit the cache before making any HTTP call
        var httpClientFactoryMock = new Mock<IHttpClientFactory>();
        var claudeHttpClient = new ClaudeHttpClient(
            httpClientFactoryMock.Object,
            _configMock.Object,
            _cache,
            _loggerMock.Object
        );

        // Act
        var result = await claudeHttpClient.CheckInteractionAsync("Aspirin", "Warfarin");

        // Assert
        Assert.Equal("Severe", result.Severity);
        Assert.Equal("Both inhibit platelet function.", result.Mechanism);

        // Verify HTTP client was never called (cache hit)
        httpClientFactoryMock.Verify(f => f.CreateClient(It.IsAny<string>()), Times.Never);
    }

    /// <summary>
    /// Tests that the service correctly deserializes a Claude JSON response.
    /// </summary>
    [Fact]
    public async Task CheckInteractionAsync_CorrectlyDeserializesClaudeJsonResponse()
    {
        // Arrange
        var aiResponse = new
        {
            content = new[]
            {
                new
                {
                    type = "text",
                    text = JsonSerializer.Serialize(new
                    {
                        severity = "Moderate",
                        mechanism = "CYP3A4 inhibition leads to increased drug levels.",
                        recommendation = "Monitor and consider dose adjustment.",
                        patientExplanation = "One medicine may make the other stronger.",
                        references = new[] { "UpToDate" }
                    })
                }
            }
        };

        var responseJson = JsonSerializer.Serialize(aiResponse);
        var messageHandler = new FakeHttpMessageHandler(responseJson, HttpStatusCode.OK);
        var httpClient = new HttpClient(messageHandler);

        var httpClientFactoryMock = new Mock<IHttpClientFactory>();
        httpClientFactoryMock.Setup(f => f.CreateClient("ClaudeClient")).Returns(httpClient);

        var cache = new MemoryCache(new MemoryCacheOptions());
        var claudeHttpClient = new ClaudeHttpClient(
            httpClientFactoryMock.Object,
            _configMock.Object,
            cache,
            _loggerMock.Object
        );

        // Act
        var result = await claudeHttpClient.CheckInteractionAsync("DrugA", "DrugB");

        // Assert
        Assert.Equal("Moderate", result.Severity);
        Assert.Equal("CYP3A4 inhibition leads to increased drug levels.", result.Mechanism);
        Assert.Contains("UpToDate", result.References);
    }

    /// <summary>
    /// Tests that an ApplicationException is thrown on HTTP 500 from Claude.
    /// </summary>
    [Fact]
    public async Task CheckInteractionAsync_ThrowsApplicationException_OnHttp500()
    {
        // Arrange
        var messageHandler = new FakeHttpMessageHandler("Internal Server Error", HttpStatusCode.InternalServerError);
        var httpClient = new HttpClient(messageHandler);

        var httpClientFactoryMock = new Mock<IHttpClientFactory>();
        httpClientFactoryMock.Setup(f => f.CreateClient("ClaudeClient")).Returns(httpClient);

        var cache = new MemoryCache(new MemoryCacheOptions());
        var claudeHttpClient = new ClaudeHttpClient(
            httpClientFactoryMock.Object,
            _configMock.Object,
            cache,
            _loggerMock.Object
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApplicationException>(
            () => claudeHttpClient.CheckInteractionAsync("DrugX", "DrugY"));

        Assert.Contains("InternalServerError", ex.Message);
    }
}

/// <summary>
/// Fake HTTP message handler for testing HTTP client calls.
/// </summary>
internal class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly string _responseContent;
    private readonly HttpStatusCode _statusCode;

    public FakeHttpMessageHandler(string responseContent, HttpStatusCode statusCode)
    {
        _responseContent = responseContent;
        _statusCode = statusCode;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(_statusCode)
        {
            Content = new StringContent(_responseContent, Encoding.UTF8, "application/json")
        };

        return Task.FromResult(response);
    }
}
