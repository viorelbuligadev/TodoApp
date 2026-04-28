using TodoApp.Web.Models;

namespace TodoApp.Web.Services;

public class TodoDetailResult
{
    public TodoItem TodoItem { get; set; } = new();
    public bool IsOwner { get; set; }
    public AccessLevel? AccessLevel { get; set; }
    public IReadOnlyList<TodoItemShare> Shares { get; set; } = Array.Empty<TodoItemShare>();
}

public interface ITodoApiClient
{
    Task<IEnumerable<TodoItem>> GetAllTodosAsync(TodoFilter filter, bool showCompleted, int? tagId);
    Task<IReadOnlyList<TodoItemShare>> GetSharedTodosAsync();
    Task<TodoDetailResult?> GetTodoDetailAsync(int id);
    Task<TodoItem?> CreateTodoAsync(string title, string? description, Priority priority, DateTime? dueDate, List<int> tagIds);
    Task<bool> UpdateTodoAsync(int id, string title, string? description, Priority priority, bool isCompleted, DateTime? dueDate, List<int> tagIds);
    Task<bool> DeleteTodoAsync(int id);
    Task<bool> ToggleTodoAsync(int id);
}
