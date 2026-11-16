using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Api.Data;

/// <summary>
/// 空庫時灌入與前端 demoData.js 相同的展示數字。
/// 資料已存在就不重灌，避免把使用者後來改過的 SQLite 蓋掉。
/// </summary>
internal static class SqliteDemoDataSeeder
{
    public static void SeedIfEmpty(AppDbContext db, DateOnly today)
    {
        if (db.Patients.Any())
        {
            return;
        }

        db.Patients.Add(new PatientProfile
        {
            Id = 1,
            Name = "Weis",
            Gender = Gender.Male,
            Phone = "0900-000-000",
            NextVisitDate = DemoDataSeeder.DemoVisitDate(today)
        });

        var items = new (string Code, string Name, string Unit, decimal Min, decimal Max, decimal[] Values)[]
        {
            ("UA", "尿酸", "mg/dL", 4.0m, 7.0m, new[] { 6.1m, 6.6m, 7.3m, 7.8m, 9.0m }),
            ("GLU", "空腹血糖", "mg/dL", 70m, 99m, new[] { 91m, 96m, 103m, 99m, 108m }),
            ("TC", "總膽固醇", "mg/dL", 130m, 200m, new[] { 176m, 188m, 205m, 194m, 182m }),
            ("TG", "三酸甘油酯", "mg/dL", 30m, 150m, new[] { 118m, 146m, 172m, 155m, 132m }),
            ("HDL", "高密度膽固醇", "mg/dL", 40m, 90m, new[] { 52m, 49m, 45m, 47m, 50m }),
            ("LDL", "低密度膽固醇", "mg/dL", 70m, 130m, new[] { 109m, 121m, 138m, 126m, 114m }),
            ("AST", "GOT", "U/L", 10m, 40m, new[] { 21m, 24m, 29m, 27m, 33m }),
            ("ALT", "GPT", "U/L", 10m, 40m, new[] { 24m, 31m, 42m, 39m, 35m }),
            ("CRE", "肌酸酐", "mg/dL", 0.70m, 1.30m, new[] { 0.90m, 0.96m, 1.02m, 0.98m, 1.08m }),
            ("HB", "血紅素", "g/dL", 13.0m, 17.5m, new[] { 15.1m, 14.8m, 14.6m, 15.0m, 14.7m })
        };

        var labDates = LabDates(today);
        for (var index = 0; index < items.Length; index++)
        {
            var item = items[index];
            db.LabItems.Add(new LabItemDefinition
            {
                Code = item.Code,
                Name = item.Name,
                Unit = item.Unit,
                NormalMin = item.Min,
                NormalMax = item.Max,
                SortOrder = index + 1
            });

            for (var point = 0; point < labDates.Count; point++)
            {
                db.LabResults.Add(new LabResult
                {
                    ItemCode = item.Code,
                    MeasuredOn = labDates[point],
                    Value = item.Values[point]
                });
            }
        }

        var systolic = new[] { 122, 128, 134, 126, 130, 138, 124, 132, 129, 141, 136, 133 };
        var diastolic = new[] { 76, 80, 84, 78, 82, 88, 77, 83, 81, 90, 86, 84 };
        var bpDates = BloodPressureDates(today);
        var periods = new[]
        {
            BloodPressurePeriod.Morning,
            BloodPressurePeriod.Noon,
            BloodPressurePeriod.Evening
        };
        for (var point = 0; point < bpDates.Count; point++)
        {
            db.BloodPressures.Add(new BloodPressureRecord
            {
                MeasuredOn = bpDates[point],
                Period = periods[point % periods.Length],
                Systolic = systolic[point],
                Diastolic = diastolic[point]
            });
        }

        db.SaveChanges();
    }

    /// <summary>
    /// 啟動時建庫（若不存在）並在空庫時灌展示資料。
    /// </summary>
    public static void Initialize(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();

        // side project 先用 EnsureCreated；之後若要正式 migration 再改 Migrate()。
        db.Database.EnsureCreated();
        SqliteSchemaPatcher.Apply(db);
        SeedIfEmpty(db, clock.Today);
    }

    private static List<DateOnly> LabDates(DateOnly today)
    {
        var dates = new List<DateOnly>();
        for (var i = 4; i >= 0; i--)
        {
            dates.Add(today.AddMonths(-3 * i));
        }

        return dates;
    }

    private static List<DateOnly> BloodPressureDates(DateOnly today)
    {
        var firstOfThisMonth = new DateOnly(today.Year, today.Month, 1);
        var dates = new List<DateOnly>();
        for (var i = 11; i >= 0; i--)
        {
            dates.Add(firstOfThisMonth.AddMonths(-i));
        }

        return dates;
    }
}
