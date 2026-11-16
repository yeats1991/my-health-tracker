namespace HealthTracker.Api.Models;

/// <summary>
/// 受檢者性別。
/// 參考值以後若要依性別分開，從這個列舉延伸即可；目前每個項目仍共用一組範圍。
/// </summary>
public enum Gender
{
    /// <summary>尚未填寫。</summary>
    Unknown = 0,

    /// <summary>男。</summary>
    Male = 1,

    /// <summary>女。</summary>
    Female = 2
}

/// <summary>
/// 性別只在 HTTP 邊界用中文進出，資料庫與記憶體裡仍存列舉。
/// </summary>
public static class GenderText
{
    public static string ToText(Gender gender) => gender switch
    {
        Gender.Male => "男",
        Gender.Female => "女",
        _ => "未填"
    };

    /// <summary>
    /// 認不得的文字回傳 false。要不要變成 HTTP 400 由 Service 決定，模型層不碰狀態碼。
    /// </summary>
    public static bool TryParse(string? text, out Gender gender)
    {
        switch (text?.Trim())
        {
            case "男":
                gender = Gender.Male;
                return true;
            case "女":
                gender = Gender.Female;
                return true;
            case null:
            case "":
            case "未填":
                gender = Gender.Unknown;
                return true;
            default:
                gender = default;
                return false;
        }
    }
}
