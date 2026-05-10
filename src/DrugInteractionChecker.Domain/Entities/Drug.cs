#nullable enable

namespace DrugInteractionChecker.Domain.Entities;

/// <summary>
/// Represents a pharmaceutical drug entity with FDA metadata.
/// </summary>
public class Drug
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? GenericName { get; set; }

    [MaxLength(50)]
    public string? NdcCode { get; set; }

    [MaxLength(100)]
    public string? DrugClass { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation: patients currently prescribed this drug.
    /// </summary>
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
