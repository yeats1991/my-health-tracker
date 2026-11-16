using HealthTracker.Api.Data;
using HealthTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Api.Repositories;

internal sealed class SqliteLabCatalogRepository : ILabCatalogRepository
{
    private readonly AppDbContext _db;

    public SqliteLabCatalogRepository(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<LabItemDefinition> GetAll()
    {
        return _db.LabItems
            .AsNoTracking()
            .OrderBy(item => item.SortOrder)
            .ToList()
            .Select(item => item.Copy())
            .ToList();
    }

    public LabItemDefinition? FindByCode(string code)
    {
        return _db.LabItems
            .AsNoTracking()
            .FirstOrDefault(item => item.Code == code.ToUpperInvariant())
            ?.Copy();
    }
}
