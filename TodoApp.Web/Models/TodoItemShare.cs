namespace TodoApp.Web.Models;

public class TodoItemShare
{
    public int Id { get; set; }
    public int TodoItemId { get; set; }
    public TodoItem TodoItem { get; set; } = new();
    public string SharedWithUserId { get; set; } = string.Empty;
    public ApplicationUser SharedWithUser { get; set; } = new();
    public AccessLevel AccessLevel { get; set; }
}