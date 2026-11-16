namespace HealthTracker.Api.Models;

/// <summary>
/// 上傳的抽血報告圖片中繼資料。實體檔案在本機 uploads/，這裡只存相對路徑與上傳資訊。
/// OCR 還沒接；先能存、能列、能下載即可。
/// </summary>
public sealed class LabReportImage
{
    public int Id { get; set; }

    /// <summary>使用者上傳時的原始檔名，下載時可當建議檔名。</summary>
    public string OriginalFileName { get; set; } = string.Empty;

    /// <summary>磁碟上實際檔名（含副檔名），例如 {guid}.jpg。</summary>
    public string StoredFileName { get; set; } = string.Empty;

    /// <summary>
    /// 相對於 uploads 根目錄的路徑，例如 lab-reports/2026/11/{guid}.jpg。
    /// 不要存絕對路徑，換機器或換部署目錄才搬得動。
    /// </summary>
    public string StoredRelativePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    /// <summary>上傳當下的 UTC 時間。</summary>
    public DateTime UploadedAtUtc { get; set; }

    /// <summary>上傳當下的本機時間（依伺服器時區）。方便在 DB 直接對帳。</summary>
    public DateTime UploadedAtLocal { get; set; }

    /// <summary>可選：這張報告對應的抽血／檢驗日，之後 OCR 或手填都能用。</summary>
    public DateOnly? ReportDate { get; set; }

    public LabReportImage Copy() => new()
    {
        Id = Id,
        OriginalFileName = OriginalFileName,
        StoredFileName = StoredFileName,
        StoredRelativePath = StoredRelativePath,
        ContentType = ContentType,
        SizeBytes = SizeBytes,
        UploadedAtUtc = UploadedAtUtc,
        UploadedAtLocal = UploadedAtLocal,
        ReportDate = ReportDate
    };
}
