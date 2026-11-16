using HealthTracker.Api.Contracts;
using HealthTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Api.Controllers;

/// <summary>
/// 檢驗數值。照片辨識還沒做，現在用新增與更新代替「從報告讀進資料庫」。
/// </summary>
[ApiController]
[Route("api/lab-results")]
public sealed class LabResultsController : ControllerBase
{
    private readonly ILabResultService _results;

    public LabResultsController(ILabResultService results)
    {
        _results = results;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<LabResultDto>> GetAll([FromQuery] DateOnly? from, [FromQuery] DateOnly? to) =>
        Ok(_results.GetAll(from, to));

    [HttpGet("{id:int}")]
    public ActionResult<LabResultDto> GetById(int id) => Ok(_results.GetById(id));

    [HttpPost]
    public ActionResult<LabResultDto> Create(CreateLabResultRequest request)
    {
        var created = _results.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<LabResultDto> Update(int id, UpdateLabResultRequest request) =>
        Ok(_results.Update(id, request.Value));
}
