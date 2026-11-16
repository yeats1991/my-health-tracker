using HealthTracker.Api.Contracts;
using HealthTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Api.Controllers;

[ApiController]
[Route("api/blood-pressures")]
public sealed class BloodPressuresController : ControllerBase
{
    private readonly IBloodPressureService _records;

    public BloodPressuresController(IBloodPressureService records)
    {
        _records = records;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<BloodPressureDto>> GetAll([FromQuery] DateOnly? from, [FromQuery] DateOnly? to) =>
        Ok(_records.GetAll(from, to));

    [HttpGet("{id:int}")]
    public ActionResult<BloodPressureDto> GetById(int id) => Ok(_records.GetById(id));

    [HttpPost]
    public ActionResult<BloodPressureDto> Create(SaveBloodPressureRequest request)
    {
        var created = _records.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<BloodPressureDto> Update(int id, SaveBloodPressureRequest request) =>
        Ok(_records.Update(id, request));

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        _records.Delete(id);
        return NoContent();
    }
}
