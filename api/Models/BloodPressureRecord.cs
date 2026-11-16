namespace HealthTracker.Api.Models;

/// <summary>
/// 一筆血壓。收縮壓與舒張壓必須成對；同一天可用 <see cref="Period"/> 區分早中晚。
/// </summary>
public sealed class BloodPressureRecord
{
    public int Id { get; set; }

    public DateOnly MeasuredOn { get; set; }

    /// <summary>量測時段：早／中／晚。</summary>
    public BloodPressurePeriod Period { get; set; } = BloodPressurePeriod.Morning;

    /// <summary>收縮壓，單位 mmHg。</summary>
    public int Systolic { get; set; }

    /// <summary>舒張壓，單位 mmHg。</summary>
    public int Diastolic { get; set; }

    public BloodPressureRecord Copy() => new()
    {
        Id = Id,
        MeasuredOn = MeasuredOn,
        Period = Period,
        Systolic = Systolic,
        Diastolic = Diastolic
    };
}
