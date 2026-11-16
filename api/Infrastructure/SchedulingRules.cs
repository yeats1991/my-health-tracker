namespace HealthTracker.Api.Infrastructure;

/// <summary>
/// 回診與抽血的共用規則。Service 與展示資料都讀這裡，避免兩邊各寫一個 3。
/// 前端的同一組數字在 web/src/domain/schedule.js。
/// </summary>
public static class SchedulingRules
{
    /// <summary>抽血日是回診日往前數的工作日天數，不含回診當天。</summary>
    public const int BloodDrawLeadBusinessDays = 3;

    /// <summary>
    /// 提醒從抽血日往前幾個日曆日開始。
    /// 含起日與抽血日當天，所以實際會亮 8 天。抽血日當天仍要看得到提醒。
    /// </summary>
    public const int ReminderLeadDays = 7;
}
