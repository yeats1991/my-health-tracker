namespace HealthTracker.Api.Contracts;

/// <summary>儀表板上方那一列個人資料。抽血日是算出來的，不是另外存的欄位。</summary>
public sealed record ProfileDto(
    string Name,
    string Gender,
    string Phone,
    DateOnly? NextVisitDate,
    DateOnly? NextBloodDrawDate);

public sealed record UpdateProfileRequest(string Name, string Gender, string Phone);

/// <summary>
/// notice：noVisit、waiting、reminder、bloodDrawPassed。
/// daysUntilBloodDraw 在抽血日當天是 0；已經過了或還沒有回診日則是 null。
/// </summary>
public sealed record AppointmentDto(
    DateOnly? NextVisitDate,
    DateOnly? NextBloodDrawDate,
    string Notice,
    int? DaysUntilBloodDraw);

public sealed record UpdateNextVisitRequest(DateOnly NextVisitDate);
