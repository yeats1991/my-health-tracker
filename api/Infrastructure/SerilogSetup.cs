using Serilog;
using Serilog.Events;

namespace HealthTracker.Api.Infrastructure;

/// <summary>
/// Serilog 檔案規則：單檔 10MB 換檔，保留約 30 天。
/// </summary>
internal static class SerilogSetup
{
    public const long FileSizeLimitBytes = 10L * 1024 * 1024;

    public const int RetainedFileCountLimit = 30;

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
                path: Path.Combine(logDirectory, "healthtracker-.log"),
                rollingInterval: RollingInterval.Day,
                fileSizeLimitBytes: FileSizeLimitBytes,
                rollOnFileSizeLimit: true,
                retainedFileCountLimit: RetainedFileCountLimit,
                shared: true,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}");
    }
}
