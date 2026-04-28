using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Api.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _repository;

    public CommentService(ICommentRepository repository)
    {
        _repository = repository;
    }

    public Task<Comment?> AddAsync(int todoItemId, string authorId, string body, int? parentCommentId = null)
    {
        return _repository.AddAsync(todoItemId, authorId, body, parentCommentId);
    }

    public Task<bool> DeleteAsync(int commentId, string callerId)
    {
        return _repository.DeleteAsync(commentId, callerId);
    }
}
