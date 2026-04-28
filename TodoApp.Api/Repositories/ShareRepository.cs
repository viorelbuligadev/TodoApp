using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;

namespace TodoApp.Api.Repositories;

public class ShareRepository : IShareRepository
{
    private readonly TodoDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ShareRepository(TodoDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<ShareResult> ShareAsync(int todoItemId, string ownerUserId, string sharedWithEmail, AccessLevel accessLevel)
    {
        var isOwner = await _context.TodoItems
            .AnyAsync(t => t.Id == todoItemId && t.UserId == ownerUserId);

        if (!isOwner)
        {
            return ShareResult.NotOwner;
        }

        var sharedWithUser = await _userManager.FindByEmailAsync(sharedWithEmail);

        if (sharedWithUser is null)
        {
            return ShareResult.UserNotFound;
        }

        var alreadyShared = await _context.TodoItemShares
            .AnyAsync(s => s.TodoItemId == todoItemId && s.SharedWithUserId == sharedWithUser.Id);

        if (alreadyShared)
        {
            return ShareResult.AlreadyShared;
        }

        var share = new TodoItemShare
        {
            TodoItemId = todoItemId,
            SharedWithUserId = sharedWithUser.Id,
            AccessLevel = accessLevel,
            SharedAt = DateTime.UtcNow
        };

        _context.TodoItemShares.Add(share);
        await _context.SaveChangesAsync();
        return ShareResult.Success;
    }

    public async Task<bool> UnshareAsync(int todoItemId, string ownerUserId, string sharedWithUserId)
    {
        var share = await _context.TodoItemShares
            .Include(s => s.TodoItem)
            .FirstOrDefaultAsync(s => s.TodoItemId == todoItemId
                && s.SharedWithUserId == sharedWithUserId
                && s.TodoItem.UserId == ownerUserId);

        if (share is null)
        {
            return false;
        }

        _context.TodoItemShares.Remove(share);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IReadOnlyList<TodoItemShare>> GetSharesForItemAsync(int todoItemId, string ownerUserId)
    {
        var isOwner = await _context.TodoItems
            .AnyAsync(t => t.Id == todoItemId && t.UserId == ownerUserId);

        if (!isOwner)
        {
            return Array.Empty<TodoItemShare>();
        }

        return await _context.TodoItemShares
            .Include(s => s.SharedWithUser)
            .Where(s => s.TodoItemId == todoItemId)
            .OrderBy(s => s.SharedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<TodoItemShare>> GetSharedWithMeAsync(string userId)
    {
        return await _context.TodoItemShares
            .Include(s => s.TodoItem)
                .ThenInclude(t => t.Tags)
            .Include(s => s.TodoItem)
                .ThenInclude(t => t.Subtasks)
            .Where(s => s.SharedWithUserId == userId)
            .OrderBy(s => s.SharedAt)
            .ToListAsync();
    }

    public async Task<TodoItemShare?> GetShareAsync(int todoItemId, string userId)
    {
        return await _context.TodoItemShares
            .Include(s => s.TodoItem)
                .ThenInclude(t => t.Tags)
            .Include(s => s.TodoItem)
                .ThenInclude(t => t.Subtasks.OrderBy(sub => sub.Order))
            .Include(s => s.TodoItem)
                .ThenInclude(t => t.Comments.OrderBy(c => c.CreatedAt))
                    .ThenInclude(c => c.Author)
            .FirstOrDefaultAsync(s => s.TodoItemId == todoItemId && s.SharedWithUserId == userId);
    }

    public async Task<bool> ToggleCompleteAsync(int todoItemId, string userId)
    {
        var hasEditAccess = await _context.TodoItemShares
            .AnyAsync(s => s.TodoItemId == todoItemId
                && s.SharedWithUserId == userId
                && s.AccessLevel == AccessLevel.Edit);

        if (!hasEditAccess)
        {
            return false;
        }

        var item = await _context.TodoItems.FindAsync(todoItemId);

        if (item is null)
        {
            return false;
        }

        item.IsCompleted = !item.IsCompleted;
        item.CompletedAt = item.IsCompleted ? DateTime.UtcNow : null;
        await _context.SaveChangesAsync();
        return true;
    }
}
