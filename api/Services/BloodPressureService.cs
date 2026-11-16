using HealthTracker.Api.Contracts;
using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Models;
using HealthTracker.Api.Repositories;

namespace HealthTracker.Api.Services;

internal sealed class BloodPressureService : IBloodPressureService
{
    private readonly IBloodPressureRepository _records;

    public BloodPressureService(IBloodPressureRepository records)
    {
        _records = records;
    }

    public IReadOnlyList<BloodPressureDto> GetAll(DateOnly? from, DateOnly? to)
    {
        return _records.GetAll()
            .Where(record => from is null || record.MeasuredOn >= from)
            .Where(record => to is null || record.MeasuredOn <= to)
            .OrderBy(record => record.MeasuredOn)
            .ThenBy(record => record.Period)
            .ThenBy(record => record.Id)
            .Select(Map)
            .ToList();
    }

    public BloodPressureDto GetById(int id)
    {
        var record = _records.FindById(id) ?? throw NotFound(id);
        return Map(record);
    }

    public BloodPressureDto Create(SaveBloodPressureRequest request)
    {
        var period = RequirePeriod(request.Period);
        Validate(request);
        var stored = _records.Add(new BloodPressureRecord
        {
            MeasuredOn = request.MeasuredOn,
            Period = period,
            Systolic = request.Systolic,
            Diastolic = request.Diastolic
        });
        return Map(stored);
    }

    public BloodPressureDto Update(int id, SaveBloodPressureRequest request)
    {
        var period = RequirePeriod(request.Period);
        Validate(request);
        var current = _records.FindById(id) ?? throw NotFound(id);
        current.MeasuredOn = request.MeasuredOn;
        current.Period = period;
        current.Systolic = request.Systolic;
        current.Diastolic = request.Diastolic;
        _records.Update(current);
        return Map(current);
    }

    public void Delete(int id)
    {
        if (!_records.Delete(id))
        {
            throw NotFound(id);
        }
    }

    private static BloodPressureDto Map(BloodPressureRecord record) => new(
        record.Id,
        record.MeasuredOn,
        BloodPressurePeriodText.ToText(record.Period),
        record.Systolic,
        record.Diastolic,
        !BloodPressureReference.SystolicInRange(record.Systolic),
        !BloodPressureReference.DiastolicInRange(record.Diastolic));

    private static BloodPressurePeriod RequirePeriod(string? text)
    {
        if (!BloodPressurePeriodText.TryParse(text, out var period))
        {
            throw new AppException(AppErrorKind.BadRequest, "時段只接受：早、中、晚。");
        }

        return period;
    }

    private static void Validate(SaveBloodPressureRequest request)
    {
        if (request.MeasuredOn == default)
        {
            throw new AppException(AppErrorKind.BadRequest, "請輸入量測日期。");
        }

        if (request.Systolic is < 50 or > 260 || request.Diastolic is < 30 or > 180)
        {
            throw new AppException(AppErrorKind.BadRequest, "收縮壓要在 50–260，舒張壓要在 30–180。");
        }

        if (request.Systolic <= request.Diastolic)
        {
            throw new AppException(AppErrorKind.BadRequest, "收縮壓要大於舒張壓。");
        }
    }

    private static AppException NotFound(int id) =>
        new(AppErrorKind.NotFound, $"找不到血壓紀錄 {id}。");
}
