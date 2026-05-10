#nullable enable

using DrugInteractionChecker.Infrastructure.ExternalClients;

namespace DrugInteractionChecker.API.Services;

/// <summary>
/// Application-layer wrapper for the OpenFDA drug lookup service.
/// </summary>
public sealed class DrugLookupService : IDrugLookupService
{
    private readonly OpenFdaClient _openFdaClient;
    private readonly ILogger<DrugLookupService> _logger;

    public DrugLookupService(OpenFdaClient openFdaClient, ILogger<DrugLookupService> logger)
    {
        _openFdaClient = openFdaClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<List<DrugSearchResult>> SearchDrugsAsync(string query)
    {
        _logger.LogInformation("DrugLookupService: searching for {Query}", query);
        return await _openFdaClient.SearchDrugsAsync(query);
    }
}
