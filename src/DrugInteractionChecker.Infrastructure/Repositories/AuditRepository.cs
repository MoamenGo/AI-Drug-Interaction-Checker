#nullable enable

using DrugInteractionChecker.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace DrugInteractionChecker.Infrastructure.Repositories;

/// <summary>
/// Repository for AuditLog entity and InteractionRecord persistence.
/// </summary>
public sealed class AuditRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<AuditRepository> _logger;

    public AuditRepository(AppDbContext context, ILogger<AuditRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new audit log entry.
    /// </summary>
    public async Task CreateAuditLogAsync(AuditLog auditLog)
    {
        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Audit log created: {Action} by {User}", auditLog.Action, auditLog.PerformedBy);
    }

    /// <summary>
    /// Saves an interaction record to the database.
    /// </summary>
    public async Task<InteractionRecord> SaveInteractionRecordAsync(InteractionRecord record)
    {
        _context.InteractionRecords.Add(record);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Interaction record saved: {Drug1} + {Drug2} = {Severity}",
            record.Drug1Name, record.Drug2Name, record.Severity);
        return record;
    }

    /// <summary>
    /// Gets an interaction record by ID.
    /// </summary>
    public async Task<InteractionRecord?> GetInteractionRecordByIdAsync(Guid id)
    {
        return await _context.InteractionRecords
            .Include(r => r.Patient)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    /// <summary>
    /// Gets paginated interaction history.
    /// </summary>
    public async Task<(List<InteractionRecord> Items, int TotalCount)> GetInteractionHistoryAsync(int page, int pageSize)
    {
        var totalCount = await _context.InteractionRecords.CountAsync();
        var items = await _context.InteractionRecords
            .OrderByDescending(r => r.CheckedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <summary>
    /// Gets dashboard statistics.
    /// </summary>
    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var todayEnd = today.AddDays(1);

        var totalChecksToday = await _context.InteractionRecords
            .CountAsync(r => r.CheckedAt >= today && r.CheckedAt < todayEnd);

        var criticalAlerts = await _context.InteractionRecords
            .CountAsync(r => r.CheckedAt >= today && r.CheckedAt < todayEnd
                         && (r.Severity == SeverityLevel.Critical || r.Severity == SeverityLevel.Severe));

        var uniqueDrugsToday = await _context.InteractionRecords
            .Where(r => r.CheckedAt >= today && r.CheckedAt < todayEnd)
            .SelectMany(r => new[] { r.Drug1Name, r.Drug2Name })
            .Distinct()
            .CountAsync();

        var recentInteractions = await _context.InteractionRecords
            .OrderByDescending(r => r.CheckedAt)
            .Take(10)
            .ToListAsync();

        return new DashboardStats
        {
            TotalChecksToday = totalChecksToday,
            CriticalAlerts = criticalAlerts,
            UniqueDrugsChecked = uniqueDrugsToday,
            RecentInteractions = recentInteractions
        };
    }
}

/// <summary>
/// Dashboard statistics model.
/// </summary>
public record DashboardStats
{
    public int TotalChecksToday { get; init; }
    public int CriticalAlerts { get; init; }
    public int UniqueDrugsChecked { get; init; }
    public List<InteractionRecord> RecentInteractions { get; init; } = new();
}
