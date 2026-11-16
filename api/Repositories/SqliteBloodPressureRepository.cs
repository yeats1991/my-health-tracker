using HealthTracker.Api.Data;
using HealthTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Api.Repositories;

internal sealed class SqliteBloodPressureRepository : IBloodPressureRepository
{
    private readonly AppDbContext _db;

    public SqliteBloodPressureRepository(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<BloodPressureRecord> GetAll()
    {
        return _db.BloodPressures
            .AsNoTracking()
            .ToList()
            .Select(record => record.Copy())
            .ToList();
    }

    public BloodPressureRecord? FindById(int id)
    {
        return _db.BloodPressures
            .AsNoTracking()
            .FirstOrDefault(record => record.Id == id)
            ?.Copy();
    }

    public BloodPressureRecord Add(BloodPressureRecord record)
    {
        var stored = record.Copy();
        stored.Id = 0;
        _db.BloodPressures.Add(stored);
        _db.SaveChanges();
        return stored.Copy();
    }

    public void Update(BloodPressureRecord record)
    {
        var stored = _db.BloodPressures.FirstOrDefault(item => item.Id == record.Id);
        if (stored is null)
        {
            throw new InvalidOperationException($"血壓紀錄 {record.Id} 不存在，Service 應先查過再更新。");
        }

        stored.MeasuredOn = record.MeasuredOn;
        stored.Period = record.Period;
        stored.Systolic = record.Systolic;
        stored.Diastolic = record.Diastolic;
        _db.SaveChanges();
    }

    public bool Delete(int id)
    {
        var stored = _db.BloodPressures.FirstOrDefault(item => item.Id == id);
        if (stored is null)
        {
            return false;
        }

        _db.BloodPressures.Remove(stored);
        _db.SaveChanges();
        return true;
    }
}
