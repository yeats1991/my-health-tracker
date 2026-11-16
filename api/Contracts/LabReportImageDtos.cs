namespace HealthTracker.Api.Contracts;

public sealed record LabReportImageDto(
    int Id,
    string OriginalFileName,
    string StoredFileName,
    string ContentType,
    long SizeBytes,
    DateTime UploadedAtUtc,
    DateTime UploadedAtLocal,
    DateOnly? ReportDate);

public sealed record UploadLabReportImageRequest(DateOnly? ReportDate);
