#nullable enable

using DrugInteractionChecker.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace DrugInteractionChecker.Infrastructure.Repositories;

/// <summary>
/// Repository for Patient entity CRUD operations.
/// </summary>
public sealed class PatientRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<PatientRepository> _logger;

    public PatientRepository(AppDbContext context, ILogger<PatientRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Gets all patients with pagination.
    /// </summary>
    public async Task<(List<Patient> Items, int TotalCount)> GetPaginatedAsync(int page, int pageSize)
    {
        var totalCount = await _context.Patients.CountAsync();
        var items = await _context.Patients
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <summary>
    /// Gets a patient by ID with their medications and interaction history.
    /// </summary>
    public async Task<Patient?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _context.Patients
            .Include(p => p.Medications)
            .Include(p => p.InteractionRecords.OrderByDescending(ir => ir.CheckedAt))
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Gets a patient by ID.
    /// </summary>
    public async Task<Patient?> GetByIdAsync(Guid id)
    {
        return await _context.Patients.FindAsync(id);
    }

    /// <summary>
    /// Creates a new patient record.
    /// </summary>
    public async Task<Patient> CreateAsync(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Created patient: {PatientName} ({PatientId})", patient.FullName, patient.Id);
        return patient;
    }
}
