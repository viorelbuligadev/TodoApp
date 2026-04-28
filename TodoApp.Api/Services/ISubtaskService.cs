using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public interface ISubtaskService
{
    Task<Subtask?> CreateAsync(CreateSubtaskRequest request, string userId);
    Task<bool> ToggleAsync(int subtaskId, string userId);
    Task<bool> DeleteAsync(int subtaskId, string userId);
}
