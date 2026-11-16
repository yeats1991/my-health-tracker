using System.Net.Http.Json;
using System.Text.Json;

namespace HealthTracker.Mvc.Services;

/// <summary>
/// MVC → API 的 HTTP 用戶端。所有對外呼叫都應走這裡，方便統一帶 Token、處理錯誤。
/// </summary>
public interface IHealthApiClient
{
    Task<JsonElement> GetAsync(string relativeUrl, CancellationToken cancellationToken = default);

    Task<JsonElement> SendJsonAsync(
        HttpMethod method,
        string relativeUrl,
        object? body,
        CancellationToken cancellationToken = default);

    Task<HttpResponseMessage> SendMultipartAsync(
        string relativeUrl,
        MultipartFormDataContent content,
        CancellationToken cancellationToken = default);

    Task<HttpResponseMessage> GetRawAsync(string relativeUrl, CancellationToken cancellationToken = default);

    Task DeleteAsync(string relativeUrl, CancellationToken cancellationToken = default);
}

internal sealed class HealthApiClient : IHealthApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;

    public HealthApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<JsonElement> GetAsync(string relativeUrl, CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync(relativeUrl, cancellationToken);
        return await ReadJsonOrThrow(response, cancellationToken);
    }

    public async Task<JsonElement> SendJsonAsync(
        HttpMethod method,
        string relativeUrl,
        object? body,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(method, relativeUrl);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        using var response = await _http.SendAsync(request, cancellationToken);
        return await ReadJsonOrThrow(response, cancellationToken);
    }

    public Task<HttpResponseMessage> SendMultipartAsync(
        string relativeUrl,
        MultipartFormDataContent content,
        CancellationToken cancellationToken = default) =>
        _http.PostAsync(relativeUrl, content, cancellationToken);

    public Task<HttpResponseMessage> GetRawAsync(string relativeUrl, CancellationToken cancellationToken = default) =>
        _http.GetAsync(relativeUrl, cancellationToken);

    public async Task DeleteAsync(string relativeUrl, CancellationToken cancellationToken = default)
    {
        using var response = await _http.DeleteAsync(relativeUrl, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException($"API DELETE {relativeUrl} 失敗：{(int)response.StatusCode} {text}");
        }
    }

    private static async Task<JsonElement> ReadJsonOrThrow(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var text = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"API {(int)response.StatusCode} {response.RequestMessage?.RequestUri}: {text}");
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return default;
        }

        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }
}
