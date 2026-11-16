using HealthTracker.Api.Contracts;
using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Models;
using HealthTracker.Api.Repositories;
using HealthTracker.Api.Storage;
using Microsoft.Extensions.Options;

namespace HealthTracker.Api.Services;

internal sealed class LabReportImageService : ILabReportImageService
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif"
    };

    private static readonly Dictionary<string, string> ExtensionByContentType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ".jpg",
        ["image/png"] = ".png",
        ["image/webp"] = ".webp",
        ["image/gif"] = ".gif"
    };

    private readonly ILabReportImageRepository _images;
    private readonly ILabReportFileStore _files;
    private readonly UploadStorageOptions _options;
    private readonly IClock _clock;

    public LabReportImageService(
        ILabReportImageRepository images,
        ILabReportFileStore files,
        IOptions<UploadStorageOptions> options,
        IClock clock)
    {
        _images = images;
        _files = files;
        _options = options.Value;
        _clock = clock;
    }

    public IReadOnlyList<LabReportImageDto> GetAll() =>
        _images.GetAll().Select(Map).ToList();

    public LabReportImageDto GetById(int id) =>
        Map(_images.FindById(id) ?? throw NotFound(id));

    public async Task<LabReportImageDto> UploadAsync(
        IFormFile file,
        DateOnly? reportDate,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length <= 0)
        {
            throw new AppException(AppErrorKind.BadRequest, "請選擇要上傳的圖片。");
        }

        var maxBytes = Math.Max(1, _options.MaxFileSizeMb) * 1024L * 1024L;
        if (file.Length > maxBytes)
        {
            throw new AppException(AppErrorKind.BadRequest, $"圖片不可超過 {_options.MaxFileSizeMb} MB。");
        }

        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType.Trim();
        if (!AllowedContentTypes.Contains(contentType))
        {
            throw new AppException(AppErrorKind.BadRequest, "只接受 JPEG、PNG、WebP、GIF。");
        }

        var extension = ExtensionByContentType[contentType];
        await using var uploadStream = file.OpenReadStream();
        var stored = await _files.SaveAsync(uploadStream, extension, cancellationToken);
        var uploadedAtUtc = _clock.UtcNow;

        var image = _images.Add(new LabReportImage
        {
            OriginalFileName = SanitizeFileName(file.FileName),
            StoredFileName = Path.GetFileName(stored.RelativePath),
            StoredRelativePath = stored.RelativePath,
            ContentType = contentType,
            SizeBytes = stored.SizeBytes,
            UploadedAtUtc = uploadedAtUtc,
            UploadedAtLocal = uploadedAtUtc.ToLocalTime(),
            ReportDate = reportDate
        });

        return Map(image);
    }

    public async Task<(Stream Content, string ContentType, string DownloadName)> OpenContentAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var image = _images.FindById(id) ?? throw NotFound(id);
        var stream = await _files.OpenReadAsync(image.StoredRelativePath, cancellationToken);
        if (stream is null)
        {
            throw new AppException(AppErrorKind.NotFound, $"圖片檔案已遺失（id={id}）。");
        }

        return (stream, image.ContentType, image.OriginalFileName);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var image = _images.FindById(id) ?? throw NotFound(id);
        await _files.DeleteAsync(image.StoredRelativePath, cancellationToken);
        if (!_images.Delete(id))
        {
            throw NotFound(id);
        }
    }

    private static LabReportImageDto Map(LabReportImage image) => new(
        image.Id,
        image.OriginalFileName,
        image.StoredFileName,
        image.ContentType,
        image.SizeBytes,
        image.UploadedAtUtc,
        image.UploadedAtLocal,
        image.ReportDate);

    private static string SanitizeFileName(string? fileName)
    {
        var name = Path.GetFileName(fileName ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            return "report.jpg";
        }

        return name.Length <= 260 ? name : name[..260];
    }

    private static AppException NotFound(int id) =>
        new(AppErrorKind.NotFound, $"找不到報告圖片 {id}。");
}
