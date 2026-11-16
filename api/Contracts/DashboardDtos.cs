namespace HealthTracker.Api.Contracts;

/// <summary>
/// 儀表板一次要的全部資料。前端若改接 API，切換區間只要重打這個網址。
/// </summary>
public sealed record DashboardDto(
    ProfileDto Profile,
    AppointmentDto Appointment,
    string Range,
    DateOnly RangeStart,
    DateOnly RangeEnd,
    IReadOnlyList<LabSeriesDto> LabSeries,
    BloodPressureSeriesDto BloodPressure);

public sealed record LabSeriesDto(
    string Code,
    string Name,
    string Unit,
    decimal NormalMin,
    decimal NormalMax,
    IReadOnlyList<LabPointDto> Points);

public sealed record LabPointDto(int Id, DateOnly MeasuredOn, decimal Value, bool OutOfRange);

public sealed record BloodPressureSeriesDto(
    int SystolicMin,
    int SystolicMax,
    int DiastolicMin,
    int DiastolicMax,
    IReadOnlyList<BloodPressurePointDto> Points);

public sealed record BloodPressurePointDto(
    int Id,
    DateOnly MeasuredOn,
    string Period,
    int Systolic,
    int Diastolic,
    bool SystolicOutOfRange,
    bool DiastolicOutOfRange);
