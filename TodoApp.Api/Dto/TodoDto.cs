using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class TodoDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string Priority { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public List<TagDto> Tags { get; set; } = new();
    public List<SubtaskDto> Subtasks { get; set; } = new();
    public int CommentCount { get; set; }

    public static TodoDto From(TodoItem item)
    {
        return new TodoDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt,
            CompletedAt = item.CompletedAt,
            Priority = item.Priority.ToString(),
            DueDate = item.DueDate,
            Tags = item.Tags.Select(TagDto.From).ToList(),
            Subtasks = item.Subtasks.OrderBy(s => s.Order).Select(SubtaskDto.From).ToList(),
            CommentCount = item.Comments.Count
        };
    }
}
