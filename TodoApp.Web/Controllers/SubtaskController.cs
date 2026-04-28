using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Web.Services;

namespace TodoApp.Web.Controllers;

[Authorize]
public class SubtaskController : Controller
{
    private readonly ISubtaskApiClient _subtaskApiClient;

    public SubtaskController(ISubtaskApiClient subtaskApiClient)
    {
        _subtaskApiClient = subtaskApiClient;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int todoItemId, string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            await _subtaskApiClient.CreateSubtaskAsync(todoItemId, title.Trim());
        }

        return RedirectToAction("Details", "Todo", new { id = todoItemId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id, int todoItemId)
    {
        await _subtaskApiClient.ToggleSubtaskAsync(id);
        return RedirectToAction("Details", "Todo", new { id = todoItemId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int todoItemId)
    {
        await _subtaskApiClient.DeleteSubtaskAsync(id);
        return RedirectToAction("Details", "Todo", new { id = todoItemId });
    }
}
