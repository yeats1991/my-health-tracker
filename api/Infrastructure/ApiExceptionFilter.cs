using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HealthTracker.Api.Infrastructure;

/// <summary>
/// 把 <see cref="AppException"/> 轉成 JSON。其他例外仍交給 ASP.NET Core 的開發人員頁。
/// </summary>
public sealed class ApiExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not AppException app)
        {
            return;
        }

        context.Result = new ObjectResult(new { message = app.Message })
        {
            StatusCode = (int)app.Kind
        };
        context.ExceptionHandled = true;
    }
}
