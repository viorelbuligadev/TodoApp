using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Api.Services;

public class SubtaskService : ISubtaskService
{
    private readonly ISubtaskRepository _repository;

    public SubtaskService(ISubtaskRepository repository)
    {
        _repository = repository;
    }

    public Task<Subtask?> CreateAsync(CreateSubtaskRequest request, string userId)
    {
        return _repository.CreateAsync(request.TodoItemId, request.Title, userId);
    }

    public Task<bool> ToggleAsync(int subtaskId, string userId)
    {
        return _repository.ToggleAsync(subtaskId, userId);
    }

    public Task<bool> DeleteAsync(int subtaskId, string userId)
    {
        return _repository.DeleteAsync(subtaskId, userId);
    }
}
