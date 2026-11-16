namespace HealthTracker.Mvc.Options;

/// <summary>後端 HealthTracker.Api 的基底網址。</summary>
public sealed class ApiOptions
{
    public const string SectionName = "Api";

    public string BaseUrl { get; set; } = "http://127.0.0.1:5265";
}
