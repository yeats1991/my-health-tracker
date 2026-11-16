namespace HealthTracker.Api.Models;

/// <summary>
/// 血壓圖上的參考帶。這是展示用的固定範圍，不是診斷標準。
/// 收縮壓 90–120、舒張壓 60–80，邊界值算在範圍內。
/// </summary>
public static class BloodPressureReference
{
    public const int SystolicMin = 90;
    public const int SystolicMax = 120;
    public const int DiastolicMin = 60;
    public const int DiastolicMax = 80;

    public static bool SystolicInRange(int systolic) =>
        systolic >= SystolicMin && systolic <= SystolicMax;

    public static bool DiastolicInRange(int diastolic) =>
        diastolic >= DiastolicMin && diastolic <= DiastolicMax;
}
