using HealthTracker.Api.Contracts;

namespace HealthTracker.Api.Services;

public interface ILabResultService
{
    IReadOnlyList<LabResultDto> GetAll(DateOnly? from, DateOnly? to);

    LabResultDto GetById(int id);

    LabResultDto Create(CreateLabResultRequest request);

    LabResultDto Update(int id, decimal value);
}
