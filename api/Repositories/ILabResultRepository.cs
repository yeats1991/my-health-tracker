using HealthTracker.Api.Models;

namespace HealthTracker.Api.Repositories;

/// <summary>
/// 檢驗數值的存取埠。
/// 回傳的是複本，呼叫端改到物件不會直接改到儲存內容，必須再呼叫 Add 或 Update。
/// 找不到時回傳 null，由 Service 決定要回 404 還是別的訊息。
/// </summary>
public interface ILabResultRepository
{
    IReadOnlyList<LabResult> GetAll();

    LabResult? FindById(int id);

    LabResult? FindByItemAndDate(string itemCode, DateOnly measuredOn);

    LabResult Add(LabResult result);

    void Update(LabResult result);
}
