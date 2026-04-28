using TodoApp.Api.Models;

namespace TodoApp.Api.Repositories;

public interface ITagRepository
{
    Task<IEnumerable<Tag>> GetAllAsync(string userId);
    Task<Tag> CreateAsync(Tag tag);
    Task<bool> DeleteAsync(int id, string userId);
}
