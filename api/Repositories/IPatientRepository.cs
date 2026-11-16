using HealthTracker.Api.Models;

namespace HealthTracker.Api.Repositories;

/// <summary>
/// 個人資料的存取埠。
/// 回診日也放在同一份 <see cref="PatientProfile"/>，但「怎麼由回診日推出抽血日」不在這裡算。
/// </summary>
public interface IPatientRepository
{
    PatientProfile Get();

    void UpdatePersonal(string name, Gender gender, string phone);

    void SetNextVisit(DateOnly nextVisitDate);

    void ClearNextVisit();
}
