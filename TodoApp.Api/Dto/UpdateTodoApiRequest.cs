using System.ComponentModel.DataAnnotations;
using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class UpdateTodoApiRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Priority Priority { get; set; } = Priority.Medium;

    public bool IsCompleted { get; set; }

    public DateTime? DueDate { get; set; }

    public List<int> TagIds { get; set; } = new();
}
