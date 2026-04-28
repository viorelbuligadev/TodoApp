namespace TodoApp.Web.Services;

public class CommentApiClient : AuthenticatedApiClient, ICommentApiClient
{
    public CommentApiClient(HttpClient httpClient, IHttpContextAccessor contextAccessor)
        : base(httpClient, contextAccessor)
    {
    }

    public async Task<bool> AddCommentAsync(int todoId, string body, int? parentCommentId)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Post, $"/api/todos/{todoId}/comments",
            new { Body = body, ParentCommentId = parentCommentId });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteCommentAsync(int id)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Delete, $"/api/comments/{id}");
        return response.IsSuccessStatusCode;
    }
}
