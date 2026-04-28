using TodoApp.Web.Models;

namespace TodoApp.Web.Services;

public class TagApiClient : AuthenticatedApiClient, ITagApiClient
{
    public TagApiClient(HttpClient httpClient, IHttpContextAccessor contextAccessor)
        : base(httpClient, contextAccessor)
    {
    }

    public async Task<IEnumerable<Tag>> GetAllTagsAsync()
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Get, "/api/tags");

        if (!response.IsSuccessStatusCode)
        {
            return Enumerable.Empty<Tag>();
        }

        var dtos = await response.Content.ReadFromJsonAsync<List<TagDto>>(JsonOptions) ?? new List<TagDto>();
        return dtos.Select(t => new Tag { Id = t.Id, Name = t.Name });
    }

    public async Task<bool> CreateTagAsync(string name)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Post, "/api/tags", new { Name = name });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTagAsync(int id)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Delete, $"/api/tags/{id}");
        return response.IsSuccessStatusCode;
    }

    private sealed class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
