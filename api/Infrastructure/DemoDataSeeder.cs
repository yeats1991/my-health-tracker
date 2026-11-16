namespace HealthTracker.Api.Infrastructure;

/// <summary>
/// 展示用排程規則的共用計算。實際灌庫改由 <c>SqliteDemoDataSeeder</c> 負責。
/// </summary>
internal static class DemoDataSeeder
{
    /// <summary>
    /// 抽血日放在四天後（碰到週末就順延），回診再往後三個工作日。
    /// 這樣「今天」會落在抽血提醒區間裡，打開儀表板就看得到跑馬燈。
    /// </summary>
    public static DateOnly DemoVisitDate(DateOnly today)
    {
        var draw = today.AddDays(4);
        while (BusinessDayCalendar.IsWeekend(draw))
        {
            draw = draw.AddDays(1);
        }

        return BusinessDayCalendar.AddBusinessDays(draw, SchedulingRules.BloodDrawLeadBusinessDays);
    }
}
