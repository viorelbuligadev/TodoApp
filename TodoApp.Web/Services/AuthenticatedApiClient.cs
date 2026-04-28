using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TodoApp.Web.Services;

public abstract class AuthenticatedApiClient
{
    protected readonly HttpClient HttpClient;
    private readonly IHttpContextAccessor _contextAccessor;

    protected static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    protected AuthenticatedApiClient(HttpClient httpClient, IHttpContextAccessor contextAccessor)
    {
        HttpClient = httpClient;
        _contextAccessor = contextAccessor;
    }

    protected async Task<HttpResponseMessage> SendAuthenticatedAsync(HttpMethod method, string url, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);
        var token = _contextAccessor.HttpContext?.User.FindFirstValue("access_token");

        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await HttpClient.SendAsync(request);
    }
}
