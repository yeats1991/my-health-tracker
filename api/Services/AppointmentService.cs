using HealthTracker.Api.Contracts;
using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Repositories;

namespace HealthTracker.Api.Services;

/// <summary>
/// 抽血日 = 回診日往前 3 個工作日。
/// 提醒從抽血日前 7 個日曆日開始，一直亮到抽血日當天。
/// </summary>
internal sealed class AppointmentService : IAppointmentService
{
    private readonly IPatientRepository _patients;
    private readonly IClock _clock;

    public AppointmentService(IPatientRepository patients, IClock clock)
    {
        _patients = patients;
        _clock = clock;
    }

    public AppointmentDto GetNext()
    {
        var visit = _patients.Get().NextVisitDate;
        if (visit is not DateOnly nextVisit)
        {
            return new AppointmentDto(null, null, "noVisit", null);
        }

        var draw = BusinessDayCalendar.SubtractBusinessDays(nextVisit, SchedulingRules.BloodDrawLeadBusinessDays);
        var reminderStarts = draw.AddDays(-SchedulingRules.ReminderLeadDays);
        var today = _clock.Today;

        if (today > draw)
        {
            return new AppointmentDto(nextVisit, draw, "bloodDrawPassed", null);
        }

        var daysUntil = draw.DayNumber - today.DayNumber;
        var notice = today >= reminderStarts ? "reminder" : "waiting";
        return new AppointmentDto(nextVisit, draw, notice, daysUntil);
    }

    public AppointmentDto SetNextVisit(DateOnly nextVisitDate)
    {
        if (nextVisitDate == default)
        {
            throw new AppException(AppErrorKind.BadRequest, "請輸入回診日期。");
        }

        _patients.SetNextVisit(nextVisitDate);
        return GetNext();
    }

    public AppointmentDto ClearNextVisit()
    {
        _patients.ClearNextVisit();
        return GetNext();
    }
}
