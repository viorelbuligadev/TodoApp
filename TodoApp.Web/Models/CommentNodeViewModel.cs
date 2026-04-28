namespace TodoApp.Web.Models;

public class CommentNodeViewModel
{
    public Comment Comment { get; set; } = null!;
    public IReadOnlyList<Comment> AllComments { get; set; } = Array.Empty<Comment>();
    public int Depth { get; set; }
    public int TodoItemId { get; set; }
    public string CurrentUserId { get; set; } = string.Empty;
    public bool IsOwner { get; set; }
}
