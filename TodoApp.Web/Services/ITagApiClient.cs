using TodoApp.Web.Models;

namespace TodoApp.Web.Services;

public interface ITagApiClient
{
    Task<IEnumerable<Tag>> GetAllTagsAsync();
    Task<bool> CreateTagAsync(string name);
    Task<bool> DeleteTagAsync(int id);
}
