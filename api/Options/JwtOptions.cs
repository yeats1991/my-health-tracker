namespace HealthTracker.Api.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "HealthTracker";

    public string Audience { get; set; } = "HealthTracker";

    public string SigningKey { get; set; } = string.Empty;
}
