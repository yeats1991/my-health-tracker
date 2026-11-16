using HealthTracker.Api.Contracts;

namespace HealthTracker.Api.Services;

public interface ILabReportImageService
{
    IReadOnlyList<LabReportImageDto> GetAll();

    LabReportImageDto GetById(int id);

    Task<LabReportImageDto> UploadAsync(
        IFormFile file,
        DateOnly? reportDate,
        CancellationToken cancellationToken = default);

    Task<(Stream Content, string ContentType, string DownloadName)> OpenContentAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
