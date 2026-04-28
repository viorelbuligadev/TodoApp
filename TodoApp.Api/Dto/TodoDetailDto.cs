using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class TodoDetailDto : TodoDto
{
    public List<CommentDto> Comments { get; set; } = new();
    public List<ShareDto> Shares { get; set; } = new();
    public bool IsOwner { get; set; }
    public string? AccessLevel { get; set; }

    public static TodoDetailDto FromDetail(TodoItem item)
    {
        var allComments = item.Comments.ToList();
        var topLevel = allComments.Where(c => c.ParentCommentId == null).ToList();

        return new TodoDetailDto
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
            CommentCount = allComments.Count,
            Comments = topLevel.Select(c => CommentDto.From(c, allComments)).ToList()
        };
    }
}
