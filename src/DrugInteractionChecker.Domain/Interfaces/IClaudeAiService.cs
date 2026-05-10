#nullable enable

using DrugInteractionChecker.Domain.Entities;

namespace DrugInteractionChecker.Domain.Interfaces;

/// <summary>
/// Defines the contract for the AI-powered drug interaction checking service.
/// </summary>
public interface IClaudeAiService
{
    /// <summary>
    /// Checks the interaction between two drugs using the Claude AI service.
    /// </summary>
    /// <param name="drug1">First drug name.</param>
    /// <param name="drug2">Second drug name.</param>
    /// <returns>Structured interaction check response.</returns>
    Task<InteractionCheckResponse> CheckInteractionAsync(string drug1, string drug2);
}

/// <summary>
/// Response from the AI drug interaction check.
/// </summary>
public record InteractionCheckResponse
{
    public string Severity { get; init; } = "None";
    public string Mechanism { get; init; } = string.Empty;
    public string Recommendation { get; init; } = string.Empty;
    public string PatientExplanation { get; init; } = string.Empty;
    public List<string> References { get; init; } = new();
}
