#nullable enable

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DrugInteractionChecker.Infrastructure.ExternalClients;

/// <summary>
/// HTTP client wrapper for the Anthropic Claude API.
/// </summary>
public sealed class ClaudeHttpClient : IClaudeAiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ClaudeHttpClient> _logger;
    private readonly string _systemPrompt;

    public ClaudeHttpClient(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IMemoryCache cache,
        ILogger<ClaudeHttpClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _cache = cache;
        _logger = logger;

        // Load system prompt from embedded file
        var promptPath = Path.Combine(AppContext.BaseDirectory, "Prompts", "DrugInteractionPrompt.txt");
        _systemPrompt = File.Exists(promptPath)
            ? File.ReadAllText(promptPath)
            : GetDefaultPrompt();
    }

    /// <inheritdoc />
    public async Task<InteractionCheckResponse> CheckInteractionAsync(string drug1, string drug2)
    {
        if (string.IsNullOrWhiteSpace(drug1) || string.IsNullOrWhiteSpace(drug2))
            throw new ApplicationException("Both drug names must be provided.");

        // Normalize cache key so order doesn't matter
        var drugs = new[] { drug1.ToLower().Trim(), drug2.ToLower().Trim() };
        Array.Sort(drugs);
        var cacheKey = $"interaction:{drugs[0]}:{drugs[1]}";

        if (_cache.TryGetValue(cacheKey, out InteractionCheckResponse? cached) && cached is not null)
        {
            _logger.LogDebug("Cache hit for interaction: {Drug1} + {Drug2}", drug1, drug2);
            return cached;
        }

        var apiKey = _configuration["Claude:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ApplicationException("Claude API key is not configured. Set Claude:ApiKey in appsettings or environment.");

        var client = _httpClientFactory.CreateClient("ClaudeClient");
        client.DefaultRequestHeaders.Clear();
        client.DefaultRequestHeaders.Add("x-api-key", apiKey);
        client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        var requestBody = new
        {
            model = "claude-sonnet-4-20250514",
            max_tokens = 1024,
            system = _systemPrompt,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = $"Check the drug interaction between: {drug1} and {drug2}. Return only the JSON object, no other text."
                }
            }
        };

        var jsonPayload = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        _logger.LogInformation("Calling Claude API for interaction check: {Drug1} + {Drug2}", drug1, drug2);

        var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
        var response = await client.PostAsync("https://api.anthropic.com/v1/messages", httpContent);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            _logger.LogError("Claude API returned {StatusCode}: {ErrorBody}", response.StatusCode, errorBody);
            throw new ApplicationException($"Claude API error ({response.StatusCode}): {errorBody}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        _logger.LogDebug("Claude raw response: {Response}", responseJson);

        var result = ParseClaudeResponse(responseJson);

        _cache.Set(cacheKey, result, TimeSpan.FromHours(24));
        _logger.LogInformation("Interaction check complete: {Drug1} + {Drug2} = {Severity}", drug1, drug2, result.Severity);

        return result;
    }

    private InteractionCheckResponse ParseClaudeResponse(string responseJson)
    {
        try
        {
            using var doc = JsonDocument.Parse(responseJson);
            var content = doc.RootElement
                .GetProperty("content")[0]
                .GetProperty("text")
                .GetString();

            if (string.IsNullOrWhiteSpace(content))
                throw new ApplicationException("Claude returned empty content.");

            // Claude might wrap JSON in markdown code blocks — strip them
            content = content.Trim();
            if (content.StartsWith("```json"))
                content = content[7..];
            else if (content.StartsWith("```"))
                content = content[3..];
            if (content.EndsWith("```"))
                content = content[..^3];
            content = content.Trim();

            var result = JsonSerializer.Deserialize<InteractionCheckResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result ?? throw new ApplicationException("Failed to deserialize Claude response.");
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse Claude response JSON");
            throw new ApplicationException($"Failed to parse Claude AI response: {ex.Message}", ex);
        }
    }

    private static string GetDefaultPrompt() =>
        """
        You are a clinical pharmacology expert integrated into a hospital pharmacy safety system.
        Your only job is to analyze drug-drug interactions and respond in structured JSON.

        When given two drug names, respond ONLY with a valid JSON object.
        No markdown. No code blocks. No explanation outside the JSON. No preamble.

        Required JSON schema:
        {
          "severity": "None | Mild | Moderate | Severe | Critical",
          "mechanism": "1-2 sentence pharmacokinetic or pharmacodynamic explanation",
          "recommendation": "1-2 sentence clinical action for the pharmacist or prescriber",
          "patientExplanation": "1 sentence in plain language safe to share directly with a patient",
          "references": ["optional string", "list of literature sources"]
        }

        Severity definitions:
        - None: No clinically significant interaction known
        - Mild: Minor effect, monitoring may be needed
        - Moderate: May require dose adjustment or closer monitoring
        - Severe: Combination should generally be avoided
        - Critical: Contraindicated — potentially life-threatening

        Rules:
        - Base all answers on established pharmacology and clinical literature.
        - If the interaction is unknown or unresearched, return severity "None" and state uncertainty in mechanism.
        - Never fabricate interactions. Prefer caution over false reassurance.
        - If either drug name is unrecognized, return severity "None" and note it in mechanism.
        - Always return valid JSON parseable by System.Text.Json.
        """;
}
