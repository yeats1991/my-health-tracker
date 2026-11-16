namespace HealthTracker.Api.Infrastructure;

/// <summary>
/// 工作日只排除週六、週日。國定假日還沒有行事曆，之後可改成查資料表，呼叫端不用改。
/// </summary>
public static class BusinessDayCalendar
{
    public static bool IsWeekend(DateOnly date) =>
        date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    /// <summary>
    /// 從 start 往前數 businessDays 個工作日，不含 start 當天。
    /// 週五往前 3 個工作日是週二。
    /// </summary>
    public static DateOnly SubtractBusinessDays(DateOnly start, int businessDays)
    {
        if (businessDays < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(businessDays));
        }

        var cursor = start;
        var remaining = businessDays;
        while (remaining > 0)
        {
            cursor = cursor.AddDays(-1);
            if (!IsWeekend(cursor))
            {
                remaining--;
            }
        }

        return cursor;
    }

    /// <summary>
    /// 從 start 往後數 businessDays 個工作日，不含 start 當天。
    /// 展示資料用它把「四天後的抽血日」推成回診日，再由 SubtractBusinessDays 驗算回來。
    /// </summary>
    public static DateOnly AddBusinessDays(DateOnly start, int businessDays)
    {
        if (businessDays < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(businessDays));
        }

        var cursor = start;
        var remaining = businessDays;
        while (remaining > 0)
        {
            cursor = cursor.AddDays(1);
            if (!IsWeekend(cursor))
            {
                remaining--;
            }
        }

        return cursor;
    }
}
