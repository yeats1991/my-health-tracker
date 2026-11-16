using HealthTracker.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

[Route("api/lab-results")]
public sealed class LabResultsGatewayController : GatewayControllerBase
{
    public LabResultsGatewayController(IHealthApiClient api) : base(api)
    {
    }

    [HttpGet]
    public Task<IActionResult> GetAll(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        var query = new List<string>();
        if (from is not null) query.Add($"from={from:yyyy-MM-dd}");
        if (to is not null) query.Add($"to={to:yyyy-MM-dd}");
        var url = query.Count == 0 ? "/api/lab-results" : "/api/lab-results?" + string.Join('&', query);
        return ProxyGetAsync(url, cancellationToken);
    }

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        ProxyGetAsync($"/api/lab-results/{id}", cancellationToken);

    [HttpPost]
    public Task<IActionResult> Create([FromBody] object body, CancellationToken cancellationToken) =>
        ProxyJsonAsync(HttpMethod.Post, "/api/lab-results", body, cancellationToken);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, [FromBody] object body, CancellationToken cancellationToken) =>
        ProxyJsonAsync(HttpMethod.Put, $"/api/lab-results/{id}", body, cancellationToken);
}
