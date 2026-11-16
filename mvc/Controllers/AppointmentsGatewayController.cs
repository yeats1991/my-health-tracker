using HealthTracker.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

[Route("api/appointments")]
public sealed class AppointmentsGatewayController : GatewayControllerBase
{
    public AppointmentsGatewayController(IHealthApiClient api) : base(api)
    {
    }

    [HttpGet("next")]
    public Task<IActionResult> GetNext(CancellationToken cancellationToken) =>
        ProxyGetAsync("/api/appointments/next", cancellationToken);

    [HttpPut("next")]
    public Task<IActionResult> SetNext([FromBody] object body, CancellationToken cancellationToken) =>
        ProxyJsonAsync(HttpMethod.Put, "/api/appointments/next", body, cancellationToken);

    [HttpDelete("next")]
    public async Task<IActionResult> ClearNext(CancellationToken cancellationToken)
    {
        try
        {
            await Api.DeleteAsync("/api/appointments/next", cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
