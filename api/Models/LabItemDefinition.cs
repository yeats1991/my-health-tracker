namespace HealthTracker.Api.Models;

/// <summary>
/// 檢驗項目的主檔：名稱、單位、目前採用的正常範圍。
/// 數值本身在 <see cref="LabResult"/>。範圍以後若隨日期改變，應另做區間表，不要把上下限寫進每一筆結果。
/// </summary>
public sealed class LabItemDefinition
{
    /// <summary>穩定代碼，例如 UA。網址與關聯都用它，不拿中文名稱當鍵。</summary>
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    /// <summary>正常範圍下緣，含此值。</summary>
    public decimal NormalMin { get; set; }

    /// <summary>正常範圍上緣，含此值。</summary>
    public decimal NormalMax { get; set; }

    /// <summary>儀表板與總表的顯示順序，數字小的在前。</summary>
    public int SortOrder { get; set; }

    public LabItemDefinition Copy() => new()
    {
        Code = Code,
        Name = Name,
        Unit = Unit,
        NormalMin = NormalMin,
        NormalMax = NormalMax,
        SortOrder = SortOrder
    };
}
