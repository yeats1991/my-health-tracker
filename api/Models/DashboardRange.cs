namespace HealthTracker.Api.Models;

/// <summary>
/// 儀表板折線圖共用的日期區間。切換一次，檢驗與血壓都用同一個起點。
/// </summary>
public enum DashboardRange
{
    ThreeMonths,
    SixMonths,
    OneYear
}

/// <summary>
/// 把網址上的 range 參數轉成列舉，並算出區間起日。
/// 起日當天的資料要包含在內。
/// </summary>
public static class DashboardRanges
{
    public static bool TryParse(string? raw, out DashboardRange range)
    {
        switch (raw?.Trim().ToLowerInvariant())
        {
            case "3m":
                range = DashboardRange.ThreeMonths;
                return true;
            case "6m":
                range = DashboardRange.SixMonths;
                return true;
            case "1y":
                range = DashboardRange.OneYear;
                return true;
            default:
                range = default;
                return false;
        }
    }

    public static string ToKey(DashboardRange range) => range switch
    {
        DashboardRange.ThreeMonths => "3m",
        DashboardRange.SixMonths => "6m",
        DashboardRange.OneYear => "1y",
        _ => throw new ArgumentOutOfRangeException(nameof(range))
    };

    /// <summary>
    /// 近 3 個月、近 6 個月、近 1 年都從今天往回推，含起日與今天。
    /// </summary>
    public static DateOnly StartOf(DashboardRange range, DateOnly today) => range switch
    {
        DashboardRange.ThreeMonths => today.AddMonths(-3),
        DashboardRange.SixMonths => today.AddMonths(-6),
        DashboardRange.OneYear => today.AddYears(-1),
        _ => throw new ArgumentOutOfRangeException(nameof(range))
    };
}
