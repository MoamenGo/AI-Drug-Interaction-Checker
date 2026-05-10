#nullable enable

using Microsoft.Extensions.Caching.Memory;

namespace DrugInteractionChecker.API.Services;

/// <summary>
/// General-purpose caching wrapper around IMemoryCache.
/// </summary>
public sealed class CacheService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CacheService> _logger;

    public CacheService(IMemoryCache cache, ILogger<CacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Gets a cached value or creates it using the factory.
    /// </summary>
    public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration)
    {
        if (_cache.TryGetValue(key, out T? cached) && cached is not null)
        {
            _logger.LogDebug("Cache hit for key: {Key}", key);
            return cached;
        }

        _logger.LogDebug("Cache miss for key: {Key}", key);
        var value = await factory();
        _cache.Set(key, value, expiration);
        return value;
    }

    /// <summary>
    /// Removes a cached value by key.
    /// </summary>
    public void Remove(string key)
    {
        _cache.Remove(key);
        _logger.LogDebug("Cache removed key: {Key}", key);
    }
}
