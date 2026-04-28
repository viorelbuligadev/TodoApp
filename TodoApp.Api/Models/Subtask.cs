using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Models;

public class Subtask
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    public int Order { get; set; }

    public int TodoItemId { get; set; }

    public TodoItem TodoItem { get; set; } = null!;
}
