using HealthTracker.Api.Contracts;
using HealthTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Api.Controllers;

/// <summary>
/// 下一次回診。抽血日由伺服器計算，請求裡不要帶抽血日。
/// </summary>
[ApiController]
[Route("api/appointments")]
public sealed class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointments;

    public AppointmentsController(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    [HttpGet("next")]
    public ActionResult<AppointmentDto> GetNext() => Ok(_appointments.GetNext());

    [HttpPut("next")]
    public ActionResult<AppointmentDto> SetNext(UpdateNextVisitRequest request) =>
        Ok(_appointments.SetNextVisit(request.NextVisitDate));

    [HttpDelete("next")]
    public ActionResult<AppointmentDto> ClearNext() => Ok(_appointments.ClearNextVisit());
}
