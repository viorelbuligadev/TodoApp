using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class SubtaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int Order { get; set; }

    public static SubtaskDto From(Subtask subtask)
    {
        return new SubtaskDto
        {
            Id = subtask.Id,
            Title = subtask.Title,
            IsCompleted = subtask.IsCompleted,
            Order = subtask.Order
        };
    }
}
