using HealthTracker.Api.Data;
using HealthTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Api.Repositories;

internal sealed class SqliteLabResultRepository : ILabResultRepository
{
    private readonly AppDbContext _db;

    public SqliteLabResultRepository(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<LabResult> GetAll()
    {
        return _db.LabResults
            .AsNoTracking()
            .ToList()
            .Select(result => result.Copy())
            .ToList();
    }

    public LabResult? FindById(int id)
    {
        return _db.LabResults
            .AsNoTracking()
            .FirstOrDefault(result => result.Id == id)
            ?.Copy();
    }

    public LabResult? FindByItemAndDate(string itemCode, DateOnly measuredOn)
    {
        var code = itemCode.ToUpperInvariant();
        return _db.LabResults
            .AsNoTracking()
            .FirstOrDefault(result => result.ItemCode == code && result.MeasuredOn == measuredOn)
            ?.Copy();
    }

    public LabResult Add(LabResult result)
    {
        var stored = result.Copy();
        stored.Id = 0;
        stored.ItemCode = stored.ItemCode.ToUpperInvariant();
        _db.LabResults.Add(stored);
        _db.SaveChanges();
        return stored.Copy();
    }

    public void Update(LabResult result)
    {
        var stored = _db.LabResults.FirstOrDefault(item => item.Id == result.Id);
        if (stored is null)
        {
            throw new InvalidOperationException($"檢驗數值 {result.Id} 不存在，Service 應先查過再更新。");
        }

        stored.ItemCode = result.ItemCode.ToUpperInvariant();
        stored.MeasuredOn = result.MeasuredOn;
        stored.Value = result.Value;
        _db.SaveChanges();
    }
}
