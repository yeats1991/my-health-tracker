using HealthTracker.Api.Contracts;
using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Models;
using HealthTracker.Api.Repositories;

namespace HealthTracker.Api.Services;

internal sealed class LabResultService : ILabResultService
{
    private readonly ILabResultRepository _results;
    private readonly ILabCatalogRepository _catalog;

    public LabResultService(ILabResultRepository results, ILabCatalogRepository catalog)
    {
        _results = results;
        _catalog = catalog;
    }

    public IReadOnlyList<LabResultDto> GetAll(DateOnly? from, DateOnly? to)
    {
        return _results.GetAll()
            .Where(result => from is null || result.MeasuredOn >= from)
            .Where(result => to is null || result.MeasuredOn <= to)
            .OrderBy(result => result.MeasuredOn)
            .ThenBy(result => result.ItemCode)
            .Select(Map)
            .ToList();
    }

    public LabResultDto GetById(int id)
    {
        var result = _results.FindById(id) ?? throw NotFound(id);
        return Map(result);
    }

    public LabResultDto Create(CreateLabResultRequest request)
    {
        var code = RequireItem(request.ItemCode);
        RequireValue(request.Value);
        if (request.MeasuredOn == default)
        {
            throw new AppException(AppErrorKind.BadRequest, "請輸入檢驗日期。");
        }

        // 同一項目同一天只留一筆。檢查與寫入之間沒有跨行程鎖，展示階段夠用。
        if (_results.FindByItemAndDate(code, request.MeasuredOn) is not null)
        {
            throw new AppException(AppErrorKind.Conflict, "這個項目在該日期已經有數值，請改用更新。");
        }

        var stored = _results.Add(new LabResult
        {
            ItemCode = code,
            MeasuredOn = request.MeasuredOn,
            Value = request.Value
        });
        return Map(stored);
    }

    public LabResultDto Update(int id, decimal value)
    {
        RequireValue(value);
        var current = _results.FindById(id) ?? throw NotFound(id);
        current.Value = value;
        _results.Update(current);
        return Map(current);
    }

    private LabResultDto Map(LabResult result)
    {
        var item = _catalog.FindByCode(result.ItemCode)
            ?? throw new AppException(AppErrorKind.BadRequest, $"找不到檢驗項目 {result.ItemCode}。");
        var outOfRange = result.Value < item.NormalMin || result.Value > item.NormalMax;
        return new LabResultDto(
            result.Id,
            item.Code,
            item.Name,
            item.Unit,
            item.NormalMin,
            item.NormalMax,
            result.MeasuredOn,
            result.Value,
            outOfRange);
    }

    private string RequireItem(string? code)
    {
        var normalized = code?.Trim() ?? string.Empty;
        if (_catalog.FindByCode(normalized) is null)
        {
            throw new AppException(AppErrorKind.BadRequest, "檢驗項目代碼不存在。");
        }

        return normalized.ToUpperInvariant();
    }

    private static void RequireValue(decimal value)
    {
        if (value < 0)
        {
            throw new AppException(AppErrorKind.BadRequest, "檢驗數值不能是負數。");
        }
    }

    private static AppException NotFound(int id) =>
        new(AppErrorKind.NotFound, $"找不到檢驗數值 {id}。");
}
