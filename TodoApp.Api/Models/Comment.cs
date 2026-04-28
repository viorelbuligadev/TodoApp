using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Models;

public class Comment
{
    public int Id { get; set; }

    [Required, MaxLength(1000)]
    public string Body { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int TodoItemId { get; set; }

    public TodoItem TodoItem { get; set; } = null!;

    public string AuthorId { get; set; } = string.Empty;

    public ApplicationUser Author { get; set; } = null!;

    public int? ParentCommentId { get; set; }

    public Comment? ParentComment { get; set; }

    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}
