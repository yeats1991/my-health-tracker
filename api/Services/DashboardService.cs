using HealthTracker.Api.Contracts;
using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Models;
using HealthTracker.Api.Repositories;

namespace HealthTracker.Api.Services;

/// <summary>
/// 把個人資料、回診、檢驗序列、血壓序列組成儀表板。
/// 它不自己保存資料，只讀其他 Service 與 Repository。
/// </summary>
internal sealed class DashboardService : IDashboardService
{
    private readonly IPatientRepository _patients;
    private readonly IAppointmentService _appointments;
    private readonly ILabCatalogRepository _catalog;
    private readonly ILabResultRepository _results;
    private readonly IBloodPressureRepository _bloodPressures;
    private readonly IClock _clock;

    public DashboardService(
        IPatientRepository patients,
        IAppointmentService appointments,
        ILabCatalogRepository catalog,
        ILabResultRepository results,
        IBloodPressureRepository bloodPressures,
        IClock clock)
    {
        _patients = patients;
        _appointments = appointments;
        _catalog = catalog;
        _results = results;
        _bloodPressures = bloodPressures;
        _clock = clock;
    }

    public DashboardDto Get(string? rangeKey)
    {
        if (!DashboardRanges.TryParse(rangeKey, out var range))
        {
            throw new AppException(AppErrorKind.BadRequest, "range 只接受 3m、6m、1y。");
        }

        var today = _clock.Today;
        var start = DashboardRanges.StartOf(range, today);
        var appointment = _appointments.GetNext();
        var profile = ProfileService.Map(_patients.Get(), appointment);

        var results = _results.GetAll();
        var series = _catalog.GetAll().Select(item =>
        {
            var points = results
                .Where(result => result.ItemCode.Equals(item.Code, StringComparison.OrdinalIgnoreCase))
                .Where(result => result.MeasuredOn >= start && result.MeasuredOn <= today)
                .OrderBy(result => result.MeasuredOn)
                .Select(result => new LabPointDto(
                    result.Id,
                    result.MeasuredOn,
                    result.Value,
                    result.Value < item.NormalMin || result.Value > item.NormalMax))
                .ToList();

            return new LabSeriesDto(item.Code, item.Name, item.Unit, item.NormalMin, item.NormalMax, points);
        }).ToList();

        var pressurePoints = _bloodPressures.GetAll()
            .Where(record => record.MeasuredOn >= start && record.MeasuredOn <= today)
            .OrderBy(record => record.MeasuredOn)
            .ThenBy(record => record.Period)
            .ThenBy(record => record.Id)
            .Select(record => new BloodPressurePointDto(
                record.Id,
                record.MeasuredOn,
                BloodPressurePeriodText.ToText(record.Period),
                record.Systolic,
                record.Diastolic,
                !BloodPressureReference.SystolicInRange(record.Systolic),
                !BloodPressureReference.DiastolicInRange(record.Diastolic)))
            .ToList();

        var pressure = new BloodPressureSeriesDto(
            BloodPressureReference.SystolicMin,
            BloodPressureReference.SystolicMax,
            BloodPressureReference.DiastolicMin,
            BloodPressureReference.DiastolicMax,
            pressurePoints);

        return new DashboardDto(
            profile,
            appointment,
            DashboardRanges.ToKey(range),
            start,
            today,
            series,
            pressure);
    }
}
