using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Web.Services;

namespace TodoApp.Web.Controllers;

[Authorize]
public class CommentController : Controller
{
    private readonly ICommentApiClient _commentApiClient;

    public CommentController(ICommentApiClient commentApiClient)
    {
        _commentApiClient = commentApiClient;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int todoItemId, string body, int? parentCommentId = null)
    {
        if (!string.IsNullOrWhiteSpace(body))
        {
            await _commentApiClient.AddCommentAsync(todoItemId, body.Trim(), parentCommentId);
        }

        return RedirectToAction("Details", "Todo", new { id = todoItemId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int todoItemId)
    {
        await _commentApiClient.DeleteCommentAsync(id);
        return RedirectToAction("Details", "Todo", new { id = todoItemId });
    }
}
