namespace TodoApp.Web.Services;

public interface ISubtaskApiClient
{
    Task<bool> CreateSubtaskAsync(int todoId, string title);
    Task<bool> ToggleSubtaskAsync(int id);
    Task<bool> DeleteSubtaskAsync(int id);
}
