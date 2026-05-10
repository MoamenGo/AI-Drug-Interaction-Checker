#nullable enable

using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace DrugInteractionChecker.Infrastructure.ExternalClients;

/// <summary>
/// HTTP client for the OpenFDA drug label API.
/// </summary>
public sealed class OpenFdaClient : IDrugLookupService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<OpenFdaClient> _logger;

    public OpenFdaClient(IHttpClientFactory httpClientFactory, IMemoryCache cache, ILogger<OpenFdaClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<List<DrugSearchResult>> SearchDrugsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<DrugSearchResult>();

        var cacheKey = $"openfda:search:{query.ToLower().Trim()}";

        if (_cache.TryGetValue(cacheKey, out List<DrugSearchResult>? cached) && cached is not null)
        {
            _logger.LogDebug("OpenFDA cache hit for query: {Query}", query);
            return cached;
        }

        try
        {
            var client = _httpClientFactory.CreateClient("OpenFdaClient");
            var encodedQuery = Uri.EscapeDataString(query);
            var url = $"/drug/label.json?search=openfda.brand_name:{encodedQuery}&limit=10";

            _logger.LogInformation("Calling OpenFDA: {Url}", url);
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("OpenFDA returned {StatusCode} for query: {Query}", response.StatusCode, query);
                return new List<DrugSearchResult>();
            }

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);
            var results = new List<DrugSearchResult>();

            if (doc.RootElement.TryGetProperty("results", out var resultsArray))
            {
                foreach (var item in resultsArray.EnumerateArray())
                {
                    if (!item.TryGetProperty("openfda", out var openfda))
                        continue;

                    var name = GetFirstArrayValue(openfda, "brand_name");
                    if (string.IsNullOrEmpty(name)) continue;

                    results.Add(new DrugSearchResult
                    {
                        Name = name,
                        GenericName = GetFirstArrayValue(openfda, "generic_name"),
                        NdcCode = GetFirstArrayValue(openfda, "product_ndc"),
                        DrugClass = GetFirstArrayValue(openfda, "pharm_class_epc")
                    });
                }
            }

            // Deduplicate by name
            results = results
                .GroupBy(r => r.Name.ToLower())
                .Select(g => g.First())
                .ToList();

            _cache.Set(cacheKey, results, TimeSpan.FromHours(1));
            _logger.LogInformation("OpenFDA returned {Count} results for query: {Query}", results.Count, query);

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling OpenFDA for query: {Query}", query);
            return new List<DrugSearchResult>();
        }
    }

    private static string? GetFirstArrayValue(JsonElement element, string propertyName)
    {
        if (element.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.Array)
        {
            var enumerator = prop.EnumerateArray();
            if (enumerator.MoveNext())
                return enumerator.Current.GetString();
        }
        return null;
    }
}
