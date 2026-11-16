using HealthTracker.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

[Route("api/blood-pressures")]
public sealed class BloodPressuresGatewayController : GatewayControllerBase
{
    public BloodPressuresGatewayController(IHealthApiClient api) : base(api)
    {
    }

    [HttpGet]
    public Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        ProxyGetAsync("/api/blood-pressures", cancellationToken);

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        ProxyGetAsync($"/api/blood-pressures/{id}", cancellationToken);

    [HttpPost]
    public Task<IActionResult> Create([FromBody] object body, CancellationToken cancellationToken) =>
        ProxyJsonAsync(HttpMethod.Post, "/api/blood-pressures", body, cancellationToken);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, [FromBody] object body, CancellationToken cancellationToken) =>
        ProxyJsonAsync(HttpMethod.Put, $"/api/blood-pressures/{id}", body, cancellationToken);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            await Api.DeleteAsync($"/api/blood-pressures/{id}", cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
