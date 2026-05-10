#nullable enable

namespace DrugInteractionChecker.Domain.Interfaces;

/// <summary>
/// Defines the contract for recording audit trail entries.
/// </summary>
public interface IAuditService
{
    /// <summary>
    /// Logs an interaction check to the audit trail.
    /// </summary>
    /// <param name="drug1">First drug name.</param>
    /// <param name="drug2">Second drug name.</param>
    /// <param name="severity">Result severity level.</param>
    /// <param name="performedBy">Username who performed the check.</param>
    /// <param name="ipAddress">Client IP address.</param>
    Task LogCheckAsync(string drug1, string drug2, string severity, string performedBy, string? ipAddress);

    /// <summary>
    /// Logs a generic action to the audit trail.
    /// </summary>
    /// <param name="action">Action description.</param>
    /// <param name="performedBy">Username.</param>
    /// <param name="details">Optional details.</param>
    /// <param name="ipAddress">Client IP address.</param>
    Task LogActionAsync(string action, string performedBy, string? details, string? ipAddress);
}
