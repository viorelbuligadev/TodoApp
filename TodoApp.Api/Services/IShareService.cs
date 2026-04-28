using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public interface IShareService
{
    Task<ShareResult> ShareAsync(int todoItemId, string ownerUserId, string sharedWithEmail, AccessLevel accessLevel);
    Task<bool> UnshareAsync(int todoItemId, string ownerUserId, string sharedWithUserId);
    Task<IReadOnlyList<TodoItemShare>> GetSharesForItemAsync(int todoItemId, string ownerUserId);
    Task<IReadOnlyList<TodoItemShare>> GetSharedWithMeAsync(string userId);
    Task<TodoItemShare?> GetShareAsync(int todoItemId, string userId);
    Task<bool> ToggleCompleteAsync(int todoItemId, string userId);
}
