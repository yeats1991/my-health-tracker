using HealthTracker.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

[Route("api/dashboard")]
public sealed class DashboardGatewayController : GatewayControllerBase
{
    public DashboardGatewayController(IHealthApiClient api) : base(api)
    {
    }

    [HttpGet]
    public Task<IActionResult> Get([FromQuery] string? range, CancellationToken cancellationToken)
    {
        var url = string.IsNullOrWhiteSpace(range)
            ? "/api/dashboard"
            : $"/api/dashboard?range={Uri.EscapeDataString(range)}";
        return ProxyGetAsync(url, cancellationToken);
    }
}
