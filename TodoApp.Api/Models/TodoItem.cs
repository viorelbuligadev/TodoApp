using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Models;

public class TodoItem
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    public Priority Priority { get; set; } = Priority.Medium;

    public DateTime? DueDate { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ICollection<Tag> Tags { get; set; } = new List<Tag>();

    public ICollection<Subtask> Subtasks { get; set; } = new List<Subtask>();

    public ICollection<TodoItemShare> Shares { get; set; } = new List<TodoItemShare>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
