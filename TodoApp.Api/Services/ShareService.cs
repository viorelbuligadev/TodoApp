using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Api.Services;

public class ShareService : IShareService
{
    private readonly IShareRepository _repository;

    public ShareService(IShareRepository repository)
    {
        _repository = repository;
    }

    public Task<ShareResult> ShareAsync(int todoItemId, string ownerUserId, string sharedWithEmail, AccessLevel accessLevel)
    {
        return _repository.ShareAsync(todoItemId, ownerUserId, sharedWithEmail, accessLevel);
    }

    public Task<bool> UnshareAsync(int todoItemId, string ownerUserId, string sharedWithUserId)
    {
        return _repository.UnshareAsync(todoItemId, ownerUserId, sharedWithUserId);
    }

    public Task<IReadOnlyList<TodoItemShare>> GetSharesForItemAsync(int todoItemId, string ownerUserId)
    {
        return _repository.GetSharesForItemAsync(todoItemId, ownerUserId);
    }

    public Task<IReadOnlyList<TodoItemShare>> GetSharedWithMeAsync(string userId)
    {
        return _repository.GetSharedWithMeAsync(userId);
    }

    public Task<TodoItemShare?> GetShareAsync(int todoItemId, string userId)
    {
        return _repository.GetShareAsync(todoItemId, userId);
    }

    public Task<bool> ToggleCompleteAsync(int todoItemId, string userId)
    {
        return _repository.ToggleCompleteAsync(todoItemId, userId);
    }
}
