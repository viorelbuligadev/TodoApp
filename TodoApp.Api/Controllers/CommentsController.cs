using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Api.Dto;
using TodoApp.Api.Services;

namespace TodoApp.Api.Controllers;

[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("api/todos/{todoId:int}/comments")]
    public async Task<IActionResult> Add(int todoId, [FromBody] AddCommentRequest request)
    {
        var body = request.Body.Trim();

        if (string.IsNullOrEmpty(body))
        {
            return BadRequest(new { message = "Comment body cannot be empty." });
        }

        var comment = await _commentService.AddAsync(todoId, UserId, body, request.ParentCommentId);

        if (comment is null)
        {
            return NotFound();
        }

        return CreatedAtAction(null, new CommentDto
        {
            Id = comment.Id,
            Body = comment.Body,
            Author = new CommentAuthorDto { Id = comment.AuthorId },
            CreatedAt = comment.CreatedAt,
            ParentCommentId = comment.ParentCommentId
        });
    }

    [HttpDelete("api/comments/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _commentService.DeleteAsync(id, UserId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
