using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public interface ITagService
{
    Task<IEnumerable<Tag>> GetAllAsync(string userId);
    Task<Tag> CreateAsync(CreateTagRequest request, string userId);
    Task<bool> DeleteAsync(int id, string userId);
}
