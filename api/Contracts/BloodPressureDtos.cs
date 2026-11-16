namespace HealthTracker.Api.Contracts;

public sealed record BloodPressureDto(
    int Id,
    DateOnly MeasuredOn,
    string Period,
    int Systolic,
    int Diastolic,
    bool SystolicOutOfRange,
    bool DiastolicOutOfRange);

public sealed record SaveBloodPressureRequest(
    DateOnly MeasuredOn,
    string Period,
    int Systolic,
    int Diastolic);
