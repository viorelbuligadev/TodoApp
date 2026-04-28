using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Dto;

public class AddCommentRequest
{
    [Required, MaxLength(1000)]
    public string Body { get; set; } = string.Empty;

    public int? ParentCommentId { get; set; }
}
