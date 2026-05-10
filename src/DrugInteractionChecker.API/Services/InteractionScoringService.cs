#nullable enable

using System.Text.Json;

namespace DrugInteractionChecker.API.Services;

/// <summary>
/// Handles severity parsing and scoring for drug interaction results.
/// </summary>
public sealed class InteractionScoringService
{
    private readonly ILogger<InteractionScoringService> _logger;

    public InteractionScoringService(ILogger<InteractionScoringService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Parses a severity string to the SeverityLevel enum.
    /// Returns SeverityLevel.None for unknown values.
    /// </summary>
    public SeverityLevel ParseSeverity(string? severity)
    {
        if (string.IsNullOrWhiteSpace(severity))
            return SeverityLevel.None;

        if (Enum.TryParse<SeverityLevel>(severity, ignoreCase: true, out var level))
            return level;

        _logger.LogWarning("Unknown severity value: {Severity}, defaulting to None", severity);
        return SeverityLevel.None;
    }

    /// <summary>
    /// Gets a numeric risk score (0-100) based on severity level.
    /// </summary>
    public int GetRiskScore(SeverityLevel severity) => severity switch
    {
        SeverityLevel.None => 0,
        SeverityLevel.Mild => 25,
        SeverityLevel.Moderate => 50,
        SeverityLevel.Severe => 75,
        SeverityLevel.Critical => 100,
        _ => 0
    };

    /// <summary>
    /// Determines if clinical review is recommended based on severity.
    /// </summary>
    public bool RequiresClinicalReview(SeverityLevel severity)
    {
        return severity >= SeverityLevel.Moderate;
    }
}
