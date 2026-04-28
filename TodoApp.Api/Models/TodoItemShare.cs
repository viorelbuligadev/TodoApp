namespace TodoApp.Api.Models;

public class TodoItemShare
{
    public int Id { get; set; }

    public int TodoItemId { get; set; }

    public TodoItem TodoItem { get; set; } = null!;

    public string SharedWithUserId { get; set; } = string.Empty;

    public ApplicationUser SharedWithUser { get; set; } = null!;

    public AccessLevel AccessLevel { get; set; }

    public DateTime SharedAt { get; set; } = DateTime.UtcNow;
}
