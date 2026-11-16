using HealthTracker.Api.Models;

namespace HealthTracker.Api.Repositories;

/// <summary>
/// 抽血報告圖片中繼資料。實體檔案由 <c>ILabReportFileStore</c> 管。
/// </summary>
public interface ILabReportImageRepository
{
    IReadOnlyList<LabReportImage> GetAll();

    LabReportImage? FindById(int id);

    LabReportImage Add(LabReportImage image);

    bool Delete(int id);
}
