#nullable enable

namespace DrugInteractionChecker.Domain.Entities;

/// <summary>
/// Represents a patient with their medication list.
/// </summary>
public class Patient
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    [MaxLength(50)]
    public string? MedicalRecordNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation: current medications for this patient.
    /// </summary>
    public ICollection<Drug> Medications { get; set; } = new List<Drug>();

    /// <summary>
    /// Navigation: interaction checks performed for this patient.
    /// </summary>
    public ICollection<InteractionRecord> InteractionRecords { get; set; } = new List<InteractionRecord>();
}
