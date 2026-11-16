namespace HealthTracker.Api.Models;

/// <summary>
/// 某一個檢驗項目在某一天的數值。一次抽血會產生多筆，每個項目一筆。
/// </summary>
public sealed class LabResult
{
    public int Id { get; set; }

    public string ItemCode { get; set; } = string.Empty;

    public DateOnly MeasuredOn { get; set; }

    public decimal Value { get; set; }

    public LabResult Copy() => new()
    {
        Id = Id,
        ItemCode = ItemCode,
        MeasuredOn = MeasuredOn,
        Value = Value
    };
}
