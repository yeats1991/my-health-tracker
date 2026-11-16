using HealthTracker.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

[Route("api/lab-report-images")]
public sealed class LabReportImagesGatewayController : GatewayControllerBase
{
    public LabReportImagesGatewayController(IHealthApiClient api) : base(api)
    {
    }

    [HttpGet]
    public Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        ProxyGetAsync("/api/lab-report-images", cancellationToken);

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        ProxyGetAsync($"/api/lab-report-images/{id}", cancellationToken);

    [HttpGet("{id:int}/content")]
    public async Task<IActionResult> GetContent(int id, CancellationToken cancellationToken)
    {
        try
        {
            var response = await Api.GetRawAsync($"/api/lab-report-images/{id}/content", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync(cancellationToken);
                return Problem(detail: text, statusCode: (int)response.StatusCode);
            }

            var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
            var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? $"report-{id}";
            return File(stream, contentType, fileName);
        }
        catch (InvalidOperationException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    }

    [HttpPost]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file, [FromForm] DateOnly? reportDate, CancellationToken cancellationToken)
    {
        if (file is null || file.Length <= 0)
        {
            return BadRequest(new { message = "請選擇要上傳的圖片。" });
        }

        try
        {
            using var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(file.OpenReadStream());
            if (!string.IsNullOrWhiteSpace(file.ContentType))
            {
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
            }

            content.Add(streamContent, "file", file.FileName);
            if (reportDate is not null)
            {
                content.Add(new StringContent(reportDate.Value.ToString("yyyy-MM-dd")), "reportDate");
            }

            using var response = await Api.SendMultipartAsync("/api/lab-report-images", content, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                Content = text,
                ContentType = "application/json"
            };
        }
        catch (InvalidOperationException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            await Api.DeleteAsync($"/api/lab-report-images/{id}", cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
