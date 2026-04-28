namespace TodoApp.Web.Services;

public class ApiTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiresAt { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}

public interface IAuthApiClient
{
    Task<ApiTokenResponse?> LoginAsync(string email, string password);
    Task<ApiTokenResponse?> RegisterAsync(string email, string password);
    Task ForgotPasswordAsync(string email, string callbackUrl);
    Task<IReadOnlyList<string>> ResetPasswordAsync(string email, string token, string newPassword);
}
