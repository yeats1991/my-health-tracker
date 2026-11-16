using HealthTracker.Api.Data;
using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Repositories;
using HealthTracker.Api.Services;
using HealthTracker.Api.Storage;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Api.DependencyInjection;

/// <summary>
/// 依賴注入的註冊點。Program.cs 只呼叫這裡，不散落 new。
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddHealthTracker(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<UploadStorageOptions>(configuration.GetSection(UploadStorageOptions.SectionName));

        var sqlitePath = configuration.GetConnectionString("HealthTracker")
            ?? "Data Source=data/healthtracker.db";
        EnsureSqliteDirectory(sqlitePath);

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(sqlitePath));

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<ILabReportFileStore, LocalLabReportFileStore>();

        // DbContext 是 Scoped，Repository / Service 跟著用 Scoped，避免跨請求共用同一個 Context。
        services.AddScoped<IPatientRepository, SqlitePatientRepository>();
        services.AddScoped<ILabCatalogRepository, SqliteLabCatalogRepository>();
        services.AddScoped<ILabResultRepository, SqliteLabResultRepository>();
        services.AddScoped<IBloodPressureRepository, SqliteBloodPressureRepository>();
        services.AddScoped<ILabReportImageRepository, SqliteLabReportImageRepository>();

        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<ILabResultService, LabResultService>();
        services.AddScoped<IBloodPressureService, BloodPressureService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ILabReportImageService, LabReportImageService>();
        return services;
    }

    /// <summary>
    /// SQLite 的資料檔若放在子資料夾，啟動前要先建好目錄，否則連線會失敗。
    /// </summary>
    private static void EnsureSqliteDirectory(string connectionString)
    {
        const string prefix = "Data Source=";
        var start = connectionString.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
        if (start < 0)
        {
            return;
        }

        var path = connectionString[(start + prefix.Length)..].Trim().Trim('"');
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
