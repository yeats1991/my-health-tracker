using HealthTracker.Mvc.Security;

namespace HealthTracker.Mvc.Services;

public sealed record LoginRequest(string Account, string Password);

public sealed record LoginResult(string Token, string Account, DateTime ExpiresAtUtc);

public interface IAuthService
{
    LoginResult Login(LoginRequest request);
}

/// <summary>
/// 展示用登入。帳密皆為 demo；之後可換成真正的使用者資料表。
/// </summary>
internal sealed class AuthService : IAuthService
{
    public const string DemoAccount = "demo";
    public const string DemoPassword = "demo";

    private readonly IJwtTokenService _tokens;

    public AuthService(IJwtTokenService tokens)
    {
        _tokens = tokens;
    }

    public LoginResult Login(LoginRequest request)
    {
        var account = request.Account?.Trim() ?? string.Empty;
        var password = request.Password ?? string.Empty;
        if (!string.Equals(account, DemoAccount, StringComparison.Ordinal) ||
            !string.Equals(password, DemoPassword, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("帳號或密碼不正確。展示帳號是 demo / demo。");
        }

        var token = _tokens.CreateToken(account, out var expiresAtUtc);
        return new LoginResult(token, account, expiresAtUtc);
    }
}
