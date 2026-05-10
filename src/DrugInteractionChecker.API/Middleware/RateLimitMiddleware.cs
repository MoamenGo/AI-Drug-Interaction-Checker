#nullable enable

namespace DrugInteractionChecker.API.Middleware;

/// <summary>
/// Logging middleware for rate limit events.
/// The actual rate limiting is handled by the built-in ASP.NET Core rate limiter.
/// This middleware logs request metadata for monitoring.
/// </summary>
public sealed class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitMiddleware> _logger;

    public RateLimitMiddleware(RequestDelegate next, ILogger<RateLimitMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var path = context.Request.Path;

        _logger.LogDebug("Request from {ClientIp} to {Path}", clientIp, path);

        await _next(context);

        // Log if the response was a 429 (Too Many Requests)
        if (context.Response.StatusCode == 429)
        {
            _logger.LogWarning("Rate limit exceeded for {ClientIp} on {Path}", clientIp, path);
        }
    }
}
