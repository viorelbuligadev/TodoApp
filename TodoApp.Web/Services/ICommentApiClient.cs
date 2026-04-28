namespace TodoApp.Web.Services;

public interface ICommentApiClient
{
    Task<bool> AddCommentAsync(int todoId, string body, int? parentCommentId);
    Task<bool> DeleteCommentAsync(int id);
}
