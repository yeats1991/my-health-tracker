using HealthTracker.Api.Contracts;
using HealthTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Api.Controllers;

/// <summary>
/// 抽血報告圖片。檔案寫進本機 uploads/，中繼資料進 SQLite。OCR 之後再接。
/// </summary>
[ApiController]
[Route("api/lab-report-images")]
[RequestSizeLimit(12 * 1024 * 1024)]
public sealed class LabReportImagesController : ControllerBase
{
    private readonly ILabReportImageService _images;

    public LabReportImagesController(ILabReportImageService images)
    {
        _images = images;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<LabReportImageDto>> GetAll() => Ok(_images.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<LabReportImageDto> GetById(int id) => Ok(_images.GetById(id));

    /// <summary>下載／預覽實體檔。前端可用這個 URL 當 img src。</summary>
    [HttpGet("{id:int}/content")]
    public async Task<IActionResult> GetContent(int id, CancellationToken cancellationToken)
    {
        var (content, contentType, downloadName) = await _images.OpenContentAsync(id, cancellationToken);
        return File(content, contentType, fileDownloadName: downloadName, enableRangeProcessing: true);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<LabReportImageDto>> Upload(
        IFormFile file,
        [FromForm] DateOnly? reportDate,
        CancellationToken cancellationToken)
    {
        var created = await _images.UploadAsync(file, reportDate, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _images.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
