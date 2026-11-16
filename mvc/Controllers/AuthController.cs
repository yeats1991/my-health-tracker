using HealthTracker.Mvc.Security;
using HealthTracker.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

/// <summary>
/// 前端登入入口。發 JWT；後續請求由 JwtAccountLoggingMiddleware 解析帳號。
/// </summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        try
        {
            var result = _auth.Login(request);
            return Ok(new LoginResponse(result.Token, result.Account, result.ExpiresAtUtc));
        }
        catch (InvalidOperationException exception)
        {
            return Unauthorized(new { message = exception.Message });
        }
    }

    /// <summary>確認目前 Token 對應的帳號（需帶 Bearer）。</summary>
    [Authorize]
    [HttpGet("me")]
    public ActionResult<object> Me()
    {
        var account = User.FindFirst(JwtClaimNames.Account)?.Value ?? "(unknown)";
        return Ok(new { account });
    }
}

public sealed record LoginResponse(string Token, string Account, DateTime ExpiresAtUtc);
