using System.Net;
using TodoApp.Web.Models;

namespace TodoApp.Web.Services;

public class ShareApiClient : AuthenticatedApiClient, IShareApiClient
{
    public ShareApiClient(HttpClient httpClient, IHttpContextAccessor contextAccessor)
        : base(httpClient, contextAccessor)
    {
    }

    public async Task<ShareResult> AddShareAsync(int todoId, string email, AccessLevel accessLevel)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Post, $"/api/todos/{todoId}/shares",
            new { Email = email, AccessLevel = accessLevel.ToString() });

        if (response.IsSuccessStatusCode)
        {
            return ShareResult.Success;
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return ShareResult.UserNotFound;
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            return ShareResult.AlreadyShared;
        }

        return ShareResult.NotOwner;
    }

    public async Task<bool> RemoveShareAsync(int todoId, string sharedWithUserId)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Delete, $"/api/todos/{todoId}/shares/{sharedWithUserId}");
        return response.IsSuccessStatusCode;
    }
}
