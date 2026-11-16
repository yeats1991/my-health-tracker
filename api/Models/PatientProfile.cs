namespace HealthTracker.Api.Models;

/// <summary>
/// 登入者的個人資料，以及「下一次回診日」。
/// 抽血日不存在這裡。它永遠由回診日往前推三個工作日，避免兩種日期各改各的。
/// </summary>
public sealed class PatientProfile
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Gender Gender { get; set; }

    public string Phone { get; set; } = string.Empty;

    /// <summary>下一次看報告的回診日。還沒預約時是 null。</summary>
    public DateOnly? NextVisitDate { get; set; }

    public PatientProfile Copy() => new()
    {
        Id = Id,
        Name = Name,
        Gender = Gender,
        Phone = Phone,
        NextVisitDate = NextVisitDate
    };
}
