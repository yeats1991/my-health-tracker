using HealthTracker.Mvc.Security;

namespace HealthTracker.Mvc.Middleware;

/// <summary>
/// 在 Authentication 之後讀取 JWT 解析結果，把目前帳號寫進 Serilog。
/// </summary>
public sealed class JwtAccountLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtAccountLoggingMiddleware> _logger;

    public JwtAccountLoggingMiddleware(RequestDelegate next, ILogger<JwtAccountLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var account = context.User.FindFirst(JwtClaimNames.Account)?.Value
                ?? context.User.Identity.Name
                ?? "(unknown)";

            _logger.LogInformation(
                "JWT 解析完成。目前帳號={Account}，Path={Method} {Path}",
                account,
                context.Request.Method,
                context.Request.Path);
        }

        await _next(context);
    }
}
