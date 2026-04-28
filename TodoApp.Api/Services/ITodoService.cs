using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoItem>> GetAllAsync(string userId, TodoFilter filter, bool showCompleted = false, int? tagId = null);
    Task<TodoItem?> GetByIdAsync(int id, string userId);
    Task<TodoItem> CreateAsync(CreateTodoRequest request, string userId);
    Task<TodoItem?> UpdateAsync(int id, UpdateTodoRequest request, string userId);
    Task<bool> DeleteAsync(int id, string userId);
    Task<bool> ToggleCompleteAsync(int id, string userId);
}
