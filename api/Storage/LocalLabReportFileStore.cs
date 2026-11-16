using Microsoft.Extensions.Options;

namespace HealthTracker.Api.Storage;

/// <summary>
/// 本機磁碟版。根目錄預設是 ContentRoot/uploads，子資料夾依上傳年月切開。
/// </summary>
internal sealed class LocalLabReportFileStore : ILabReportFileStore
{
    private readonly string _rootPath;

    public LocalLabReportFileStore(IOptions<UploadStorageOptions> options, IHostEnvironment environment)
    {
        var configured = options.Value.RootPath?.Trim();
        _rootPath = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(environment.ContentRootPath, "uploads")
            : Path.GetFullPath(configured);

        Directory.CreateDirectory(_rootPath);
    }

    public async Task<StoredLabReportFile> SaveAsync(
        Stream content,
        string extension,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var folderRelative = Path.Combine("lab-reports", now.ToString("yyyy"), now.ToString("MM"));
        var folderAbsolute = Path.Combine(_rootPath, folderRelative);
        Directory.CreateDirectory(folderAbsolute);

        var fileName = $"{Guid.NewGuid():N}{NormalizeExtension(extension)}";
        var absolutePath = Path.Combine(folderAbsolute, fileName);
        await using (var file = new FileStream(
            absolutePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true))
        {
            await content.CopyToAsync(file, cancellationToken);
        }

        var info = new FileInfo(absolutePath);
        // DB 一律存用正斜線的相對路徑，Windows / Linux 都能讀。
        var relativePath = Path.Combine(folderRelative, fileName).Replace('\\', '/');
        return new StoredLabReportFile(relativePath, info.Length);
    }

    public Task<Stream?> OpenReadAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!TryResolveSafePath(relativePath, out var absolutePath) || !File.Exists(absolutePath))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = new FileStream(
            absolutePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true);
        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (TryResolveSafePath(relativePath, out var absolutePath) && File.Exists(absolutePath))
        {
            File.Delete(absolutePath);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 擋 path traversal：解析後必須仍落在 uploads 根目錄底下。
    /// </summary>
    private bool TryResolveSafePath(string relativePath, out string absolutePath)
    {
        absolutePath = string.Empty;
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return false;
        }

        var combined = Path.GetFullPath(Path.Combine(_rootPath, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        var rootWithSep = _rootPath.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!combined.StartsWith(rootWithSep, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(combined, _rootPath, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        absolutePath = combined;
        return true;
    }

    private static string NormalizeExtension(string extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            return ".bin";
        }

        return extension.StartsWith('.') ? extension.ToLowerInvariant() : "." + extension.ToLowerInvariant();
    }
}

/// <summary>上傳根目錄設定。空字串表示用 ContentRoot/uploads。</summary>
public sealed class UploadStorageOptions
{
    public const string SectionName = "UploadStorage";

    public string RootPath { get; set; } = string.Empty;

    /// <summary>單檔上限，單位 MB。</summary>
    public int MaxFileSizeMb { get; set; } = 10;
}
