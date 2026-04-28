namespace TodoApp.Web.Services;

public class SubtaskApiClient : AuthenticatedApiClient, ISubtaskApiClient
{
    public SubtaskApiClient(HttpClient httpClient, IHttpContextAccessor contextAccessor)
        : base(httpClient, contextAccessor)
    {
    }

    public async Task<bool> CreateSubtaskAsync(int todoId, string title)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Post, $"/api/todos/{todoId}/subtasks", new { Title = title });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ToggleSubtaskAsync(int id)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Post, $"/api/subtasks/{id}/toggle");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteSubtaskAsync(int id)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Delete, $"/api/subtasks/{id}");
        return response.IsSuccessStatusCode;
    }
}
