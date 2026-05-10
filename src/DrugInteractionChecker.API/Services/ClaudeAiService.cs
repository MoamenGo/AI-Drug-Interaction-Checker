#nullable enable

using DrugInteractionChecker.Infrastructure.ExternalClients;

namespace DrugInteractionChecker.API.Services;

/// <summary>
/// Application-layer wrapper for the Claude AI interaction checking service.
/// Delegates to the infrastructure ClaudeHttpClient.
/// </summary>
public sealed class ClaudeAiService : IClaudeAiService
{
    private readonly ClaudeHttpClient _claudeClient;
    private readonly ILogger<ClaudeAiService> _logger;

    public ClaudeAiService(ClaudeHttpClient claudeClient, ILogger<ClaudeAiService> logger)
    {
        _claudeClient = claudeClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<InteractionCheckResponse> CheckInteractionAsync(string drug1, string drug2)
    {
        _logger.LogInformation("ClaudeAiService: checking interaction between {Drug1} and {Drug2}", drug1, drug2);
        return await _claudeClient.CheckInteractionAsync(drug1, drug2);
    }
}
