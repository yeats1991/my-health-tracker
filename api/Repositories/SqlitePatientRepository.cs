using HealthTracker.Api.Data;
using HealthTracker.Api.Models;

namespace HealthTracker.Api.Repositories;

/// <summary>
/// SQLite 版個人資料。展示階段假設只有一位受檢者（Id = 1）。
/// </summary>
internal sealed class SqlitePatientRepository : IPatientRepository
{
    private readonly AppDbContext _db;

    public SqlitePatientRepository(AppDbContext db)
    {
        _db = db;
    }

    public PatientProfile Get() => RequireProfile().Copy();

    public void UpdatePersonal(string name, Gender gender, string phone)
    {
        var profile = RequireProfile();
        profile.Name = name;
        profile.Gender = gender;
        profile.Phone = phone;
        _db.SaveChanges();
    }

    public void SetNextVisit(DateOnly nextVisitDate)
    {
        var profile = RequireProfile();
        profile.NextVisitDate = nextVisitDate;
        _db.SaveChanges();
    }

    public void ClearNextVisit()
    {
        var profile = RequireProfile();
        profile.NextVisitDate = null;
        _db.SaveChanges();
    }

    private PatientProfile RequireProfile()
    {
        return _db.Patients.SingleOrDefault(item => item.Id == 1)
            ?? throw new InvalidOperationException("找不到 Id=1 的受檢者。資料庫可能尚未 Seed。");
    }
}
