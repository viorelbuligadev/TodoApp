using TodoApp.Api.Models;

namespace TodoApp.Api.Repositories;

public interface ITodoRepository
{
    Task<IEnumerable<TodoItem>> GetAllAsync(string userId, TodoFilter filter, bool showCompleted = false, int? tagId = null);
    Task<TodoItem?> GetByIdAsync(int id, string userId);
    Task<TodoItem> CreateAsync(TodoItem item, IEnumerable<int> tagIds);
    Task<TodoItem?> UpdateAsync(TodoItem item, string userId, IEnumerable<int> tagIds);
    Task<bool> DeleteAsync(int id, string userId);
    Task<bool> ExistsAsync(int id);
}
