#nullable enable

namespace DrugInteractionChecker.Domain.Interfaces;

/// <summary>
/// Defines the contract for searching drugs from external data sources.
/// </summary>
public interface IDrugLookupService
{
    /// <summary>
    /// Searches for drugs matching the given query.
    /// </summary>
    /// <param name="query">Partial drug name or keyword.</param>
    /// <returns>List of matching drug search results.</returns>
    Task<List<DrugSearchResult>> SearchDrugsAsync(string query);
}

/// <summary>
/// Represents a drug search result from the OpenFDA API.
/// </summary>
public record DrugSearchResult
{
    public string Name { get; init; } = string.Empty;
    public string? GenericName { get; init; }
    public string? NdcCode { get; init; }
    public string? DrugClass { get; init; }
}
