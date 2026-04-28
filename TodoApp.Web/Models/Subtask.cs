namespace TodoApp.Web.Models;

public class Subtask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int Order { get; set; }
    public int TodoItemId { get; set; }
}