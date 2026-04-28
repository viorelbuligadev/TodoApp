using TodoApp.Web.Models;

namespace TodoApp.Web.Services;

public interface IShareApiClient
{
    Task<ShareResult> AddShareAsync(int todoId, string email, AccessLevel accessLevel);
    Task<bool> RemoveShareAsync(int todoId, string sharedWithUserId);
}
