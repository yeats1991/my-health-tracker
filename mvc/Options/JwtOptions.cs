namespace HealthTracker.Mvc.Options;

/// <summary>
/// JWT 簽發與驗證設定。必須與 API 的 Jwt 區段使用同一組 Issuer / Audience / Key。
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "HealthTracker";

    public string Audience { get; set; } = "HealthTracker";

    /// <summary>對稱金鑰，開發用；正式環境請改成機密存放。</summary>
    public string SigningKey { get; set; } = string.Empty;

    /// <summary>Token 有效分鐘數。</summary>
    public int ExpireMinutes { get; set; } = 480;
}
