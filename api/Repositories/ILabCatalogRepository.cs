using HealthTracker.Api.Models;

namespace HealthTracker.Api.Repositories;

/// <summary>
/// 檢驗項目主檔。範圍現在是固定的；之後若改成依日期或性別變動，換實作即可。
/// </summary>
public interface ILabCatalogRepository
{
    IReadOnlyList<LabItemDefinition> GetAll();

    LabItemDefinition? FindByCode(string code);
}
