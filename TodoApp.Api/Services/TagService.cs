using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Api.Services;

public class TagService : ITagService
{
    private readonly ITagRepository _repository;

    public TagService(ITagRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Tag>> GetAllAsync(string userId)
    {
        return _repository.GetAllAsync(userId);
    }

    public Task<Tag> CreateAsync(CreateTagRequest request, string userId)
    {
        var tag = new Tag
        {
            Name = request.Name,
            UserId = userId
        };

        return _repository.CreateAsync(tag);
    }

    public Task<bool> DeleteAsync(int id, string userId)
    {
        return _repository.DeleteAsync(id, userId);
    }
}
