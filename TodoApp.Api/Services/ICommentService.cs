using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public interface ICommentService
{
    Task<Comment?> AddAsync(int todoItemId, string authorId, string body, int? parentCommentId = null);
    Task<bool> DeleteAsync(int commentId, string callerId);
}
