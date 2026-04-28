using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class CommentDto
{
    public int Id { get; set; }
    public string Body { get; set; } = string.Empty;
    public CommentAuthorDto Author { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public int? ParentCommentId { get; set; }
    public List<CommentDto> Replies { get; set; } = new();

    public static CommentDto From(Comment comment, IReadOnlyList<Comment> allComments)
    {
        var children = allComments.Where(c => c.ParentCommentId == comment.Id).ToList();

        return new CommentDto
        {
            Id = comment.Id,
            Body = comment.Body,
            Author = new CommentAuthorDto
            {
                Id = comment.AuthorId,
                Email = comment.Author.Email ?? string.Empty
            },
            CreatedAt = comment.CreatedAt,
            ParentCommentId = comment.ParentCommentId,
            Replies = children.Select(c => From(c, allComments)).ToList()
        };
    }
}

public class CommentAuthorDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
