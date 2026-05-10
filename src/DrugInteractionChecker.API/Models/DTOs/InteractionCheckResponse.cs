#nullable enable

namespace DrugInteractionChecker.API.Models.DTOs;

/// <summary>
/// Response DTO for drug interaction check results.
/// Re-exports the domain InteractionCheckResponse with an additional record ID.
/// </summary>
public record InteractionCheckResponseDto
{
    public Guid Id { get; init; }
    public string Drug1 { get; init; } = string.Empty;
    public string Drug2 { get; init; } = string.Empty;
    public string Severity { get; init; } = "None";
    public string Mechanism { get; init; } = string.Empty;
    public string Recommendation { get; init; } = string.Empty;
    public string PatientExplanation { get; init; } = string.Empty;
    public List<string> References { get; init; } = new();
    public DateTime CheckedAt { get; init; }
    public string? CheckedBy { get; init; }
}
