namespace HealthTracker.Api.Contracts;

public sealed record LabResultDto(
    int Id,
    string ItemCode,
    string ItemName,
    string Unit,
    decimal NormalMin,
    decimal NormalMax,
    DateOnly MeasuredOn,
    decimal Value,
    bool OutOfRange);

public sealed record CreateLabResultRequest(string ItemCode, DateOnly MeasuredOn, decimal Value);

/// <summary>總表現階段只改數值，不改項目與日期。</summary>
public sealed record UpdateLabResultRequest(decimal Value);
