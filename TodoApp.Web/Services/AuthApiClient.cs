using System.Text.Json;
using System.Text.Json.Serialization;

namespace TodoApp.Web.Services;

public class AuthApiClient : IAuthApiClient
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public AuthApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiTokenResponse?> LoginAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = password });

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<ApiTokenResponse>(JsonOptions);
    }

    public async Task<ApiTokenResponse?> RegisterAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/register", new { Email = email, Password = password });

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<ApiTokenResponse>(JsonOptions);
    }

    public async Task ForgotPasswordAsync(string email, string callbackUrl)
    {
        await _httpClient.PostAsJsonAsync("/api/auth/forgot-password", new { Email = email, CallbackUrl = callbackUrl });
    }

    public async Task<IReadOnlyList<string>> ResetPasswordAsync(string email, string token, string newPassword)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/reset-password",
            new { Email = email, Token = token, NewPassword = newPassword });

        if (response.IsSuccessStatusCode)
        {
            return Array.Empty<string>();
        }

        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>(JsonOptions);
        return body?.Errors ?? Array.Empty<string>();
    }

    private sealed class ErrorResponse
    {
        public IReadOnlyList<string> Errors { get; set; } = Array.Empty<string>();
    }
}
