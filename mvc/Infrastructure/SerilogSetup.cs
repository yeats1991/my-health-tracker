using Serilog;
using Serilog.Events;

namespace HealthTracker.Mvc.Infrastructure;

/// <summary>
/// 與 API 相同規則：單檔 10MB 換檔，保留約 30 天。
/// </summary>
internal static class SerilogSetup
{
    public static void Configure(LoggerConfiguration configuration, string contentRoot)
    {
        var logDirectory = Path.Combine(contentRoot, "logs");
        Directory.CreateDirectory(logDirectory);

        configuration
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                path: Path.Combine(logDirectory, "healthtracker-mvc-.log"),
                rollingInterval: RollingInterval.Day,
                fileSizeLimitBytes: 10L * 1024 * 1024,
                rollOnFileSizeLimit: true,
                retainedFileCountLimit: 30,
                shared: true,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}");
    }
}
