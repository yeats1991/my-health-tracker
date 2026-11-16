namespace HealthTracker.Api.Infrastructure;

/// <summary>
/// 業務規則擋下來的錯誤。Service 丟這個，不自己組 HTTP 回應。
/// <see cref="ApiExceptionFilter"/> 負責把它變成狀態碼。
/// </summary>
public enum AppErrorKind
{
    BadRequest = 400,
    NotFound = 404,
    Conflict = 409
}

public sealed class AppException : Exception
{
    public AppException(AppErrorKind kind, string message)
        : base(message)
    {
        Kind = kind;
    }

    public AppErrorKind Kind { get; }
}
