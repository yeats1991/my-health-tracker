using HealthTracker.Api.Contracts;

namespace HealthTracker.Api.Services;

public interface IDashboardService
{
    DashboardDto Get(string? rangeKey);
}
