using System.Text.Json;
using HealthTracker.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

/// <summary>
/// 前端 → MVC → API 的轉發基底。需登入（Bearer JWT）。
/// </summary>
[Authorize]
[ApiController]
public abstract class GatewayControllerBase : ControllerBase
{
    protected GatewayControllerBase(IHealthApiClient api)
    {
        Api = api;
    }

    protected IHealthApiClient Api { get; }

    protected async Task<IActionResult> ProxyGetAsync(string relativeUrl, CancellationToken cancellationToken)
    {
        try
        {
            var json = await Api.GetAsync(relativeUrl, cancellationToken);
            return Content(json.GetRawText(), "application/json");
        }
        catch (InvalidOperationException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    }

    protected async Task<IActionResult> ProxyJsonAsync(
        HttpMethod method,
        string relativeUrl,
        object? body,
        CancellationToken cancellationToken)
    {
        try
        {
            var json = await Api.SendJsonAsync(method, relativeUrl, body, cancellationToken);
            if (json.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
            {
                return NoContent();
            }

            return Content(json.GetRawText(), "application/json");
        }
        catch (InvalidOperationException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
