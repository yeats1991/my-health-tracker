using HealthTracker.Api.Contracts;

namespace HealthTracker.Api.Services;

public interface IBloodPressureService
{
    IReadOnlyList<BloodPressureDto> GetAll(DateOnly? from, DateOnly? to);

    BloodPressureDto GetById(int id);

    BloodPressureDto Create(SaveBloodPressureRequest request);

    BloodPressureDto Update(int id, SaveBloodPressureRequest request);

    void Delete(int id);
}
