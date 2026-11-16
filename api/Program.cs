using System.Text;
using HealthTracker.Api.Data;
using HealthTracker.Api.DependencyInjection;
using HealthTracker.Api.Infrastructure;
using HealthTracker.Api.Middleware;
using HealthTracker.Api.Options;
using HealthTracker.Api.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using Serilog;

// 先建暫用 logger，啟動早期錯誤也能寫進檔案。
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
        SerilogSetup.Configure(configuration, context.HostingEnvironment.ContentRootPath));

    var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
        ?? throw new InvalidOperationException("缺少 Jwt 設定。");
    if (string.IsNullOrWhiteSpace(jwt.SigningKey) || jwt.SigningKey.Length < 32)
    {
        throw new InvalidOperationException("Jwt:SigningKey 至少需要 32 字元。");
    }

    // Controller 只接收介面。具體類別註冊在 AddHealthTracker。
    // 預設所有 API 都要 JWT；Swagger 文件頁本身不受此 filter 影響。
    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ApiExceptionFilter>();
        options.Filters.Add(new AuthorizeFilter(new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build()));
    });
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddHealthTracker(builder.Configuration);

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                ClockSkew = TimeSpan.FromMinutes(1),
                NameClaimType = JwtClaimNames.Account
            };
        });
    builder.Services.AddAuthorization();

    // 上傳上限與設定檔 UploadStorage:MaxFileSizeMb 對齊，並留一點餘裕給 multipart 邊界。
    var maxUploadMb = builder.Configuration.GetValue("UploadStorage:MaxFileSizeMb", 10);
    var maxUploadBytes = Math.Max(1, maxUploadMb) * 1024L * 1024L + (512 * 1024);
    builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
    {
        options.MultipartBodyLengthLimit = maxUploadBytes;
    });
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.Limits.MaxRequestBodySize = maxUploadBytes;
    });

    // Vue(5173) 與 MVC(5280) 都可能打進來；正式鏈是 Vue → MVC → API。
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("web", policy =>
        {
            policy.WithOrigins(
                    "http://localhost:5173",
                    "http://127.0.0.1:5173",
                    "http://localhost:5280",
                    "http://127.0.0.1:5280")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });

    var app = builder.Build();

    SqliteDemoDataSeeder.Initialize(app.Services);

    // 每一個 HTTP 請求都寫一筆（方法、路徑、狀態碼、耗時）。
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath}{QueryString} responded {StatusCode} in {Elapsed:0.0000} ms";
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("QueryString", httpContext.Request.QueryString.HasValue
                ? httpContext.Request.QueryString.Value
                : string.Empty);
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
        };
    });

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseCors("web");
    app.UseAuthentication();
    app.UseMiddleware<JwtAccountLoggingMiddleware>();
    app.UseAuthorization();
    app.MapControllers();
    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "應用程式啟動失敗");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
