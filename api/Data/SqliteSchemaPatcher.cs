using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Api.Data;

/// <summary>
/// EnsureCreated 不會幫既有庫加欄位。這裡用輕量 ALTER 補齊 side project 需要的新欄。
/// </summary>
internal static class SqliteSchemaPatcher
{
    public static void Apply(AppDbContext db)
    {
        EnsureColumn(db, "lab_report_images", "StoredFileName", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(db, "lab_report_images", "UploadedAtLocal", "TEXT NOT NULL DEFAULT '0001-01-01 00:00:00'");
        // 0 = Morning（早）。舊資料沒時段時先當早上。
        EnsureColumn(db, "blood_pressures", "Period", "INTEGER NOT NULL DEFAULT 0");

        var needsBackfill = db.LabReportImages
            .Where(item => item.StoredFileName == string.Empty || item.UploadedAtLocal == default)
            .ToList();

        if (needsBackfill.Count == 0)
        {
            return;
        }

        foreach (var image in needsBackfill)
        {
            if (string.IsNullOrWhiteSpace(image.StoredFileName))
            {
                image.StoredFileName = Path.GetFileName(image.StoredRelativePath);
            }

            if (image.UploadedAtLocal == default)
            {
                // 舊資料當初沒記本機時間，先用 UTC 對齊；新上傳會寫真正的本機時間。
                image.UploadedAtLocal = image.UploadedAtUtc;
            }
        }

        db.SaveChanges();
    }

    private static void EnsureColumn(AppDbContext db, string table, string column, string sqlType)
    {
        var connection = db.Database.GetDbConnection();
        var shouldClose = connection.State != System.Data.ConnectionState.Open;
        if (shouldClose)
        {
            connection.Open();
        }

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = $"PRAGMA table_info('{table}')";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var name = reader.GetString(1);
                if (string.Equals(name, column, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
        }
        finally
        {
            if (shouldClose)
            {
                connection.Close();
            }
        }

        // table / column 皆由本專案常數傳入，不是外部輸入。
#pragma warning disable EF1002
        db.Database.ExecuteSqlRaw($"ALTER TABLE {table} ADD COLUMN {column} {sqlType}");
#pragma warning restore EF1002
    }
}
