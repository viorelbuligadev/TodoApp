using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Api.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _repository;

    public TodoService(ITodoRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<TodoItem>> GetAllAsync(string userId, TodoFilter filter, bool showCompleted = false, int? tagId = null)
    {
        return _repository.GetAllAsync(userId, filter, showCompleted, tagId);
    }

    public Task<TodoItem?> GetByIdAsync(int id, string userId)
    {
        return _repository.GetByIdAsync(id, userId);
    }

    public Task<TodoItem> CreateAsync(CreateTodoRequest request, string userId)
    {
        var item = new TodoItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };

        return _repository.CreateAsync(item, request.TagIds);
    }

    public Task<TodoItem?> UpdateAsync(int id, UpdateTodoRequest request, string userId)
    {
        var item = new TodoItem
        {
            Id = id,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            IsCompleted = request.IsCompleted
        };

        return _repository.UpdateAsync(item, userId, request.TagIds);
    }

    public async Task<bool> ToggleCompleteAsync(int id, string userId)
    {
        var item = await _repository.GetByIdAsync(id, userId);

        if (item is null)
        {
            return false;
        }

        var updated = new TodoItem
        {
            Id = id,
            Title = item.Title,
            Description = item.Description,
            Priority = item.Priority,
            DueDate = item.DueDate,
            IsCompleted = !item.IsCompleted
        };

        var existingTagIds = item.Tags.Select(t => t.Id);
        var result = await _repository.UpdateAsync(updated, userId, existingTagIds);

        return result is not null;
    }

    public Task<bool> DeleteAsync(int id, string userId)
    {
        return _repository.DeleteAsync(id, userId);
    }
}
