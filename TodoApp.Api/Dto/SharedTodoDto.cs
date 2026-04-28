using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class SharedTodoDto : TodoDto
{
    public string AccessLevel { get; set; } = string.Empty;

    public static SharedTodoDto FromShare(TodoItemShare share)
    {
        var item = share.TodoItem;

        return new SharedTodoDto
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
            CommentCount = item.Comments.Count,
            AccessLevel = share.AccessLevel.ToString()
        };
    }
}
