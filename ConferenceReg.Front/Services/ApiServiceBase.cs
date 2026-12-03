using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConferenceReg.Front.Services;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public ApiException(HttpStatusCode statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}

public abstract class ApiServiceBase
{
    protected readonly HttpClient Http;

    // Имена свойств в camelCase, перечисления – строками (как в API)
    protected static readonly JsonSerializerOptions JsonOptions =
        new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

    protected ApiServiceBase(HttpClient http)
    {
        Http = http;
    }

    protected async Task<T?> HttpGetAsync<T>(string url)
    {
        var response = await Http.GetAsync(url);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return default;
        }
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
    }

    protected async Task<T?> HttpPostAsync<T>(string url, object body)
    {
        var response = await Http.PostAsJsonAsync(url, body, JsonOptions);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
    }

    protected async Task HttpPutAsync(string url, object body)
    {
        var response = await Http.PutAsJsonAsync(url, body, JsonOptions);
        await EnsureSuccessAsync(response);
    }

    protected async Task HttpDeleteAsync(string url)
    {
        var response = await Http.DeleteAsync(url);
        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }
        string text = await response.Content.ReadAsStringAsync();
        throw new ApiException(response.StatusCode, ExtractMessage(text, response.StatusCode));
    }

    // API возвращает либо текст ошибки, либо JSON с описанием ошибок проверки данных
    private static string ExtractMessage(string text, HttpStatusCode status)
    {
        if (String.IsNullOrWhiteSpace(text))
        {
            return $"Ошибка запроса: {(int)status} {status}";
        }
        try
        {
            using var document = JsonDocument.Parse(text);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = errors.EnumerateObject()
                        .SelectMany(p => p.Value.EnumerateArray().Select(e => e.GetString() ?? String.Empty));
                    return String.Join("; ", messages);
                }
                if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                {
                    return title.GetString() ?? text;
                }
            }
        }
        catch (JsonException)
        {
            // не JSON – возвращаем текст как есть
        }
        return text;
    }
}
