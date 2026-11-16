using HealthTracker.Api.Data;
using HealthTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Api.Repositories;

internal sealed class SqliteLabReportImageRepository : ILabReportImageRepository
{
    private readonly AppDbContext _db;

    public SqliteLabReportImageRepository(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<LabReportImage> GetAll()
    {
        return _db.LabReportImages
            .AsNoTracking()
            .OrderByDescending(item => item.UploadedAtUtc)
            .ToList()
            .Select(item => item.Copy())
            .ToList();
    }

    public LabReportImage? FindById(int id)
    {
        return _db.LabReportImages
            .AsNoTracking()
            .FirstOrDefault(item => item.Id == id)
            ?.Copy();
    }

    public LabReportImage Add(LabReportImage image)
    {
        var stored = image.Copy();
        stored.Id = 0;
        _db.LabReportImages.Add(stored);
        _db.SaveChanges();
        return stored.Copy();
    }

    public bool Delete(int id)
    {
        var stored = _db.LabReportImages.FirstOrDefault(item => item.Id == id);
        if (stored is null)
        {
            return false;
        }

        _db.LabReportImages.Remove(stored);
        _db.SaveChanges();
        return true;
    }
}
