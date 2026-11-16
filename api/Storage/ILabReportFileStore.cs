namespace HealthTracker.Api.Storage;

/// <summary>
/// 抽血報告圖檔的實體儲存埠。現在寫本機 uploads/；之後若改物件儲存，換實作即可。
/// </summary>
public interface ILabReportFileStore
{
    /// <summary>
    /// 把上傳串流寫進 uploads/，回傳相對路徑與實際寫入大小。
    /// <paramref name="extension"/> 含點，例如 ".jpg"。
    /// </summary>
    Task<StoredLabReportFile> SaveAsync(
        Stream content,
        string extension,
        CancellationToken cancellationToken = default);

    /// <summary>依相對路徑開啟讀取串流。找不到時回傳 null。</summary>
    Task<Stream?> OpenReadAsync(string relativePath, CancellationToken cancellationToken = default);

    /// <summary>刪除實體檔。檔案不存在時視為成功。</summary>
    Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}

public sealed record StoredLabReportFile(string RelativePath, long SizeBytes);
