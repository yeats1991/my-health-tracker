namespace HealthTracker.Api.Models;

/// <summary>
/// 血壓量測時段。同一天可有早／中／晚多筆。
/// </summary>
public enum BloodPressurePeriod
{
    Morning = 0,
    Noon = 1,
    Evening = 2
}

/// <summary>時段在 HTTP 邊界用中文「早／中／晚」進出。</summary>
public static class BloodPressurePeriodText
{
    public static string ToText(BloodPressurePeriod period) => period switch
    {
        BloodPressurePeriod.Morning => "早",
        BloodPressurePeriod.Noon => "中",
        BloodPressurePeriod.Evening => "晚",
        _ => "早"
    };

    public static bool TryParse(string? text, out BloodPressurePeriod period)
    {
        switch (text?.Trim())
        {
            case "早":
            case "morning":
                period = BloodPressurePeriod.Morning;
                return true;
            case "中":
            case "noon":
                period = BloodPressurePeriod.Noon;
                return true;
            case "晚":
            case "evening":
                period = BloodPressurePeriod.Evening;
                return true;
            default:
                period = default;
                return false;
        }
    }
}
