using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public class CreateTodoRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public DateTime? DueDate { get; set; }
    public List<int> TagIds { get; set; } = new();
}
