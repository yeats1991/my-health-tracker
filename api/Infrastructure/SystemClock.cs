namespace HealthTracker.Api.Infrastructure;

/// <summary>
/// 今天的日期。業務邏輯不要直接呼叫 DateTime.Today，測試或跨夜時才換得了實作。
/// </summary>
public interface IClock
{
    DateOnly Today { get; }

    DateTime UtcNow { get; }
}

public sealed class SystemClock : IClock
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public DateTime UtcNow => DateTime.UtcNow;
}
