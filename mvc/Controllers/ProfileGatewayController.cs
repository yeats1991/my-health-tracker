using HealthTracker.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

[Route("api/profile")]
public sealed class ProfileGatewayController : GatewayControllerBase
{
    public ProfileGatewayController(IHealthApiClient api) : base(api)
    {
    }

    [HttpGet]
    public Task<IActionResult> Get(CancellationToken cancellationToken) =>
        ProxyGetAsync("/api/profile", cancellationToken);

    [HttpPut]
    public Task<IActionResult> Update([FromBody] object body, CancellationToken cancellationToken) =>
        ProxyJsonAsync(HttpMethod.Put, "/api/profile", body, cancellationToken);
}
