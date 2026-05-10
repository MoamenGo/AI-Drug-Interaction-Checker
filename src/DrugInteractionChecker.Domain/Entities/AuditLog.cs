#nullable enable

namespace DrugInteractionChecker.Domain.Entities;

/// <summary>
/// Immutable audit log entry tracking all system actions.
/// </summary>
public class AuditLog
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? PerformedBy { get; set; }

    public DateTime PerformedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(4000)]
    public string? Details { get; set; }

    [MaxLength(50)]
    public string? IpAddress { get; set; }
}
