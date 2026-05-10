#nullable enable

using DrugInteractionChecker.Domain.Enums;

namespace DrugInteractionChecker.Domain.Entities;

/// <summary>
/// Stores the result of a drug-drug interaction check performed by the AI service.
/// </summary>
public class InteractionRecord
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Drug1Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Drug2Name { get; set; } = string.Empty;

    public SeverityLevel Severity { get; set; } = SeverityLevel.None;

    [MaxLength(2000)]
    public string? Mechanism { get; set; }

    [MaxLength(2000)]
    public string? Recommendation { get; set; }

    [MaxLength(2000)]
    public string? PatientExplanation { get; set; }

    [MaxLength(200)]
    public string? CheckedBy { get; set; }

    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Optional FK to the patient this check was performed for.
    /// </summary>
    public Guid? PatientId { get; set; }

    [ForeignKey(nameof(PatientId))]
    public Patient? Patient { get; set; }

    /// <summary>
    /// Full raw JSON response from the AI service for audit purposes.
    /// </summary>
    public string? RawAiResponse { get; set; }
}
