using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;

namespace TodoApp.Api.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync(string userId, TodoFilter filter, bool showCompleted = false, int? tagId = null)
    {
        var today = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);

        var query = _context.TodoItems
            .Include(t => t.Tags)
            .Include(t => t.Subtasks)
            .Where(t => t.UserId == userId);

        if (!showCompleted)
        {
            query = query.Where(t => !t.IsCompleted);
        }

        if (tagId.HasValue)
        {
            query = query.Where(t => t.Tags.Any(tag => tag.Id == tagId.Value));
        }

        query = filter switch
        {
            TodoFilter.Today => query.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date == today),
            TodoFilter.Week => query.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date >= StartOfWeek(today) && t.DueDate.Value.Date <= StartOfWeek(today).AddDays(6)),
            TodoFilter.Month => query.Where(t => t.DueDate.HasValue && t.DueDate.Value.Month == today.Month && t.DueDate.Value.Year == today.Year),
            _ => query
        };

        return await query
            .OrderBy(t => !t.DueDate.HasValue)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<TodoItem?> GetByIdAsync(int id, string userId)
    {
        return await _context.TodoItems
            .Include(t => t.Tags)
            .Include(t => t.Subtasks.OrderBy(s => s.Order))
            .Include(t => t.Comments.OrderBy(c => c.CreatedAt))
                .ThenInclude(c => c.Author)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<TodoItem> CreateAsync(TodoItem item, IEnumerable<int> tagIds)
    {
        var tagIdList = tagIds.ToList();

        if (tagIdList.Count > 0)
        {
            var tags = await _context.Tags
                .Where(t => tagIdList.Contains(t.Id) && t.UserId == item.UserId)
                .ToListAsync();

            foreach (var tag in tags)
            {
                item.Tags.Add(tag);
            }
        }

        _context.TodoItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<TodoItem?> UpdateAsync(TodoItem item, string userId, IEnumerable<int> tagIds)
    {
        var existing = await _context.TodoItems
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.Id == item.Id && t.UserId == userId);

        if (existing is null)
        {
            return null;
        }

        existing.Title = item.Title;
        existing.Description = item.Description;
        existing.Priority = item.Priority;
        existing.DueDate = item.DueDate;

        if (item.IsCompleted && !existing.IsCompleted)
        {
            existing.CompletedAt = DateTime.UtcNow;
        }
        else if (!item.IsCompleted)
        {
            existing.CompletedAt = null;
        }

        existing.IsCompleted = item.IsCompleted;

        var tagIdList = tagIds.ToList();
        var tags = tagIdList.Count > 0
            ? await _context.Tags.Where(t => tagIdList.Contains(t.Id) && t.UserId == userId).ToListAsync()
            : new List<Tag>();

        existing.Tags.Clear();

        foreach (var tag in tags)
        {
            existing.Tags.Add(tag);
        }

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var item = await _context.TodoItems
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (item is null)
        {
            return false;
        }

        _context.TodoItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.TodoItems.AnyAsync(t => t.Id == id);
    }

    private static DateTime StartOfWeek(DateTime date)
    {
        var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-diff);
    }
}
