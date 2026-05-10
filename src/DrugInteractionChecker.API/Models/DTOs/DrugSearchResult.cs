#nullable enable

namespace DrugInteractionChecker.API.Models.DTOs;

/// <summary>
/// DTO for drug search results from the OpenFDA API.
/// Re-exports the domain DrugSearchResult.
/// </summary>
public record DrugSearchResultDto
{
    public string Name { get; init; } = string.Empty;
    public string? GenericName { get; init; }
    public string? NdcCode { get; init; }
    public string? DrugClass { get; init; }
}
