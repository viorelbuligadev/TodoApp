using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;

namespace TodoApp.Api.Repositories;

public class SubtaskRepository : ISubtaskRepository
{
    private readonly TodoDbContext _context;

    public SubtaskRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<Subtask?> CreateAsync(int todoItemId, string title, string userId)
    {
        var isOwner = await _context.TodoItems
            .AnyAsync(t => t.Id == todoItemId && t.UserId == userId);

        if (!isOwner)
        {
            var hasEditAccess = await _context.TodoItemShares
                .AnyAsync(s => s.TodoItemId == todoItemId
                    && s.SharedWithUserId == userId
                    && s.AccessLevel == AccessLevel.Edit);

            if (!hasEditAccess)
            {
                return null;
            }
        }

        var nextOrder = await _context.Subtasks
            .Where(s => s.TodoItemId == todoItemId)
            .Select(s => (int?)s.Order)
            .MaxAsync() ?? 0;

        var subtask = new Subtask
        {
            Title = title,
            IsCompleted = false,
            Order = nextOrder + 1,
            TodoItemId = todoItemId
        };

        _context.Subtasks.Add(subtask);
        await _context.SaveChangesAsync();
        return subtask;
    }

    public async Task<bool> ToggleAsync(int subtaskId, string userId)
    {
        var subtask = await _context.Subtasks
            .Include(s => s.TodoItem)
            .FirstOrDefaultAsync(s => s.Id == subtaskId);

        if (subtask is null)
        {
            return false;
        }

        if (subtask.TodoItem.UserId != userId)
        {
            var hasEditAccess = await _context.TodoItemShares
                .AnyAsync(s => s.TodoItemId == subtask.TodoItemId
                    && s.SharedWithUserId == userId
                    && s.AccessLevel == AccessLevel.Edit);

            if (!hasEditAccess)
            {
                return false;
            }
        }

        subtask.IsCompleted = !subtask.IsCompleted;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int subtaskId, string userId)
    {
        var subtask = await _context.Subtasks
            .Include(s => s.TodoItem)
            .FirstOrDefaultAsync(s => s.Id == subtaskId);

        if (subtask is null)
        {
            return false;
        }

        if (subtask.TodoItem.UserId != userId)
        {
            var hasEditAccess = await _context.TodoItemShares
                .AnyAsync(s => s.TodoItemId == subtask.TodoItemId
                    && s.SharedWithUserId == userId
                    && s.AccessLevel == AccessLevel.Edit);

            if (!hasEditAccess)
            {
                return false;
            }
        }

        _context.Subtasks.Remove(subtask);
        await _context.SaveChangesAsync();
        return true;
    }
}
