namespace TodoApp.Api.Dto;

public class LogoutRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
