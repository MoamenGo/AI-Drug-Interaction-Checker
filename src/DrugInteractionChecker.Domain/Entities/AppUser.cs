#nullable enable

using Microsoft.AspNetCore.Identity;

namespace DrugInteractionChecker.Domain.Entities;

/// <summary>
/// Application user extending ASP.NET Core Identity with clinical role metadata.
/// </summary>
public class AppUser : IdentityUser
{
    [MaxLength(200)]
    public string? FullName { get; set; }

    /// <summary>
    /// Clinical role: Pharmacist, Doctor, or Admin.
    /// </summary>
    [MaxLength(50)]
    public string Role { get; set; } = "Pharmacist";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
