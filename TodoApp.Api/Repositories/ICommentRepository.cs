using TodoApp.Api.Models;

namespace TodoApp.Api.Repositories;

public interface ICommentRepository
{
    Task<Comment?> AddAsync(int todoItemId, string authorId, string body, int? parentCommentId = null);
    Task<bool> DeleteAsync(int commentId, string callerId);
}
