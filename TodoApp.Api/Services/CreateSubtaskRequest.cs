namespace TodoApp.Api.Services;

public class CreateSubtaskRequest
{
    public int TodoItemId { get; set; }
    public string Title { get; set; } = string.Empty;
}
