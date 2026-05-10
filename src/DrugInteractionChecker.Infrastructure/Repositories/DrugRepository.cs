#nullable enable

using DrugInteractionChecker.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace DrugInteractionChecker.Infrastructure.Repositories;

/// <summary>
/// Repository for Drug entity CRUD operations.
/// </summary>
public sealed class DrugRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<DrugRepository> _logger;

    public DrugRepository(AppDbContext context, ILogger<DrugRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Finds a drug by its exact name (case-insensitive).
    /// </summary>
    public async Task<Drug?> GetByNameAsync(string name)
    {
        return await _context.Drugs
            .FirstOrDefaultAsync(d => d.Name.ToLower() == name.ToLower());
    }

    /// <summary>
    /// Gets a drug by its primary key.
    /// </summary>
    public async Task<Drug?> GetByIdAsync(Guid id)
    {
        return await _context.Drugs.FindAsync(id);
    }

    /// <summary>
    /// Searches drugs by partial name match.
    /// </summary>
    public async Task<List<Drug>> SearchAsync(string query)
    {
        return await _context.Drugs
            .Where(d => d.Name.ToLower().Contains(query.ToLower()))
            .Take(20)
            .ToListAsync();
    }

    /// <summary>
    /// Creates a new drug record.
    /// </summary>
    public async Task<Drug> CreateAsync(Drug drug)
    {
        _context.Drugs.Add(drug);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Created drug: {DrugName} ({DrugId})", drug.Name, drug.Id);
        return drug;
    }

    /// <summary>
    /// Gets or creates a drug by name — used when saving interaction records.
    /// </summary>
    public async Task<Drug> GetOrCreateAsync(string name, string? genericName = null, string? ndcCode = null, string? drugClass = null)
    {
        var existing = await GetByNameAsync(name);
        if (existing is not null) return existing;

        var drug = new Drug
        {
            Name = name,
            GenericName = genericName,
            NdcCode = ndcCode,
            DrugClass = drugClass
        };

        return await CreateAsync(drug);
    }
}
