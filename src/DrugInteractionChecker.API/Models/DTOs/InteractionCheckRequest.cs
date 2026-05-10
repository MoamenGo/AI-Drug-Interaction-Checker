#nullable enable

using System.ComponentModel.DataAnnotations;

namespace DrugInteractionChecker.API.Models.DTOs;

/// <summary>
/// Request DTO for checking drug interactions.
/// </summary>
public record InteractionCheckRequest
{
    /// <summary>First drug name.</summary>
    [Required(ErrorMessage = "Drug1 is required.")]
    [MaxLength(200)]
    public string Drug1 { get; init; } = string.Empty;

    /// <summary>Second drug name.</summary>
    [Required(ErrorMessage = "Drug2 is required.")]
    [MaxLength(200)]
    public string Drug2 { get; init; } = string.Empty;

    /// <summary>Optional patient ID to associate the check with.</summary>
    public Guid? PatientId { get; init; }
}
