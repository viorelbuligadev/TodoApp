namespace TodoApp.Web.Models;

public class Comment
{
    public int Id { get; set; }
    public string Body { get; set; } = string.Empty;
    public ApplicationUser Author { get; set; } = new();
    public string AuthorId => Author.Id;
    public DateTime CreatedAt { get; set; }
    public int? ParentCommentId { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    public int TodoItemId { get; set; }
}