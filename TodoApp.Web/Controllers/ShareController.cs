using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Web.Models;
using TodoApp.Web.Services;

namespace TodoApp.Web.Controllers;

[Authorize]
public class ShareController : Controller
{
    private readonly IShareApiClient _shareApiClient;

    public ShareController(IShareApiClient shareApiClient)
    {
        _shareApiClient = shareApiClient;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int todoItemId, string email, AccessLevel accessLevel)
    {
        var result = await _shareApiClient.AddShareAsync(todoItemId, email.Trim(), accessLevel);

        TempData["ShareMessage"] = result switch
        {
            ShareResult.UserNotFound => "No registered user found with that email address.",
            ShareResult.AlreadyShared => "This todo is already shared with that user.",
            ShareResult.NotOwner => "You don't have permission to share this todo.",
            _ => null
        };

        return RedirectToAction("Details", "Todo", new { id = todoItemId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int todoItemId, string sharedWithUserId)
    {
        await _shareApiClient.RemoveShareAsync(todoItemId, sharedWithUserId);
        return RedirectToAction("Details", "Todo", new { id = todoItemId });
    }
}
