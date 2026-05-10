#nullable enable

namespace DrugInteractionChecker.API.Services;

/// <summary>
/// Service for recording audit trail entries.
/// </summary>
public sealed class AuditService : IAuditService
{
    private readonly AuditRepository _auditRepository;
    private readonly ILogger<AuditService> _logger;

    public AuditService(AuditRepository auditRepository, ILogger<AuditService> logger)
    {
        _auditRepository = auditRepository;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task LogCheckAsync(string drug1, string drug2, string severity, string performedBy, string? ipAddress)
    {
        var auditLog = new AuditLog
        {
            Action = "DrugInteractionCheck",
            PerformedBy = performedBy,
            Details = $"Checked interaction: {drug1} + {drug2} → Severity: {severity}",
            IpAddress = ipAddress
        };

        await _auditRepository.CreateAuditLogAsync(auditLog);
        _logger.LogInformation("Audit: {Action} by {User} — {Details}", auditLog.Action, performedBy, auditLog.Details);
    }

    /// <inheritdoc />
    public async Task LogActionAsync(string action, string performedBy, string? details, string? ipAddress)
    {
        var auditLog = new AuditLog
        {
            Action = action,
            PerformedBy = performedBy,
            Details = details,
            IpAddress = ipAddress
        };

        await _auditRepository.CreateAuditLogAsync(auditLog);
        _logger.LogInformation("Audit: {Action} by {User}", action, performedBy);
    }
}
