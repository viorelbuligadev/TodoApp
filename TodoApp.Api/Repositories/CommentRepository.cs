using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;

namespace TodoApp.Api.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly TodoDbContext _context;

    public CommentRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<Comment?> AddAsync(int todoItemId, string authorId, string body, int? parentCommentId = null)
    {
        var isOwner = await _context.TodoItems
            .AnyAsync(t => t.Id == todoItemId && t.UserId == authorId);

        if (!isOwner)
        {
            var hasAccess = await _context.TodoItemShares
                .AnyAsync(s => s.TodoItemId == todoItemId && s.SharedWithUserId == authorId);

            if (!hasAccess)
            {
                return null;
            }
        }

        var comment = new Comment
        {
            TodoItemId = todoItemId,
            AuthorId = authorId,
            Body = body,
            ParentCommentId = parentCommentId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<bool> DeleteAsync(int commentId, string callerId)
    {
        var comment = await _context.Comments
            .Include(c => c.TodoItem)
            .FirstOrDefaultAsync(c => c.Id == commentId);

        if (comment is null)
        {
            return false;
        }

        var isAuthor = comment.AuthorId == callerId;
        var isTodoOwner = comment.TodoItem.UserId == callerId;

        if (!isAuthor && !isTodoOwner)
        {
            return false;
        }

        var idsToDelete = await CollectDescendantIdsAsync(commentId);
        idsToDelete.Add(commentId);

        await _context.Comments
            .Where(c => idsToDelete.Contains(c.Id))
            .ExecuteDeleteAsync();

        return true;
    }

    private async Task<List<int>> CollectDescendantIdsAsync(int parentId)
    {
        var childIds = await _context.Comments
            .Where(c => c.ParentCommentId == parentId)
            .Select(c => c.Id)
            .ToListAsync();

        var result = new List<int>(childIds);

        foreach (var childId in childIds)
        {
            result.AddRange(await CollectDescendantIdsAsync(childId));
        }

        return result;
    }
}
