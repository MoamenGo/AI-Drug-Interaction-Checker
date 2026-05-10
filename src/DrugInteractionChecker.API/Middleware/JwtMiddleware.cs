#nullable enable

namespace DrugInteractionChecker.API.Middleware;

/// <summary>
/// Custom JWT middleware for additional claims processing.
/// The primary JWT validation is handled by the built-in JwtBearerAuthentication middleware.
/// This middleware adds extra context (username) to HttpContext.Items for downstream use.
/// </summary>
public sealed class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtMiddleware> _logger;

    public JwtMiddleware(RequestDelegate next, ILogger<JwtMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Extract username from authenticated claims for easy access in controllers
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var username = context.User.Identity.Name;
            var role = context.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            context.Items["Username"] = username;
            context.Items["UserRole"] = role;

            _logger.LogDebug("Authenticated request from user: {Username}, role: {Role}", username, role);
        }

        await _next(context);
    }
}
