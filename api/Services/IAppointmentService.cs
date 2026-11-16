using HealthTracker.Api.Contracts;

namespace HealthTracker.Api.Services;

/// <summary>
/// 回診日的讀寫，以及抽血日、提醒狀態的計算。
/// </summary>
public interface IAppointmentService
{
    AppointmentDto GetNext();

    AppointmentDto SetNextVisit(DateOnly nextVisitDate);

    AppointmentDto ClearNextVisit();
}
