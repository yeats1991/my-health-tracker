using HealthTracker.Api.Models;

namespace HealthTracker.Api.Repositories;

/// <summary>
/// 血壓紀錄的存取埠。同一天可以有多筆，因為早晚可能各量一次。
/// </summary>
public interface IBloodPressureRepository
{
    IReadOnlyList<BloodPressureRecord> GetAll();

    BloodPressureRecord? FindById(int id);

    BloodPressureRecord Add(BloodPressureRecord record);

    void Update(BloodPressureRecord record);

    bool Delete(int id);
}
