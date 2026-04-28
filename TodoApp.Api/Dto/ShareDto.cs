using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class ShareDto
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AccessLevel { get; set; } = string.Empty;
    public DateTime SharedAt { get; set; }

    public static ShareDto From(TodoItemShare share)
    {
        return new ShareDto
        {
            UserId = share.SharedWithUserId,
            Email = share.SharedWithUser.Email ?? string.Empty,
            AccessLevel = share.AccessLevel.ToString(),
            SharedAt = share.SharedAt
        };
    }
}
