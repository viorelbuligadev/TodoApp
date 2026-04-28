using TodoApp.Api.Models;

namespace TodoApp.Api.Repositories;

public interface ISubtaskRepository
{
    Task<Subtask?> CreateAsync(int todoItemId, string title, string userId);
    Task<bool> ToggleAsync(int subtaskId, string userId);
    Task<bool> DeleteAsync(int subtaskId, string userId);
}
