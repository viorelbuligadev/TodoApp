using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Web.Models;
using TodoApp.Web.Services;

namespace TodoApp.Web.Controllers;

[Authorize]
public class TodoController : Controller
{
    private readonly ITodoApiClient _todoApiClient;
    private readonly ITagApiClient _tagApiClient;

    public TodoController(ITodoApiClient todoApiClient, ITagApiClient tagApiClient)
    {
        _todoApiClient = todoApiClient;
        _tagApiClient = tagApiClient;
    }

    public async Task<IActionResult> Index(TodoFilter filter = TodoFilter.Today, bool showCompleted = false, int? tagId = null)
    {
        var items = await _todoApiClient.GetAllTodosAsync(filter, showCompleted, tagId);
        var tags = await _tagApiClient.GetAllTagsAsync();

        ViewBag.Filter = filter;
        ViewBag.ShowCompleted = showCompleted;
        ViewBag.TagId = tagId;
        ViewBag.Tags = tags;

        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        var tags = await _tagApiClient.GetAllTagsAsync();
        var model = new TodoItemViewModel
        {
            AvailableTags = tags.Select(t => new TagViewModel { Id = t.Id, Name = t.Name }).ToList()
        };
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var tags = await _tagApiClient.GetAllTagsAsync();
            model.AvailableTags = tags.Select(t => new TagViewModel { Id = t.Id, Name = t.Name }).ToList();
            return View(model);
        }

        var created = await _todoApiClient.CreateTodoAsync(model.Title, model.Description, model.Priority, model.DueDate, model.SelectedTagIds);

        if (created is null)
        {
            ModelState.AddModelError(string.Empty, "Failed to create todo. Please try again.");
            var tags = await _tagApiClient.GetAllTagsAsync();
            model.AvailableTags = tags.Select(t => new TagViewModel { Id = t.Id, Name = t.Name }).ToList();
            return View(model);
        }

        TempData["Success"] = "Todo created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var detail = await _todoApiClient.GetTodoDetailAsync(id);

        if (detail is null || !detail.IsOwner)
        {
            return NotFound();
        }

        var tags = await _tagApiClient.GetAllTagsAsync();
        var item = detail.TodoItem;

        var model = new TodoItemViewModel
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            Priority = item.Priority,
            DueDate = item.DueDate,
            SelectedTagIds = item.Tags.Select(t => t.Id).ToList(),
            AvailableTags = tags.Select(t => new TagViewModel { Id = t.Id, Name = t.Name }).ToList()
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var tags = await _tagApiClient.GetAllTagsAsync();
            model.AvailableTags = tags.Select(t => new TagViewModel { Id = t.Id, Name = t.Name }).ToList();
            return View(model);
        }

        var updated = await _todoApiClient.UpdateTodoAsync(
            id, model.Title, model.Description, model.Priority, model.IsCompleted, model.DueDate, model.SelectedTagIds);

        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = "Todo updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var detail = await _todoApiClient.GetTodoDetailAsync(id);

        if (detail is null)
        {
            return NotFound();
        }

        ViewBag.IsOwner = detail.IsOwner;
        ViewBag.AccessLevel = detail.AccessLevel;
        ViewBag.Shares = detail.Shares;
        ViewBag.CurrentUserId = GetCurrentUserId();

        return View(detail.TodoItem);
    }

    public async Task<IActionResult> SharedWithMe()
    {
        var shares = await _todoApiClient.GetSharedTodosAsync();
        return View(shares);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var detail = await _todoApiClient.GetTodoDetailAsync(id);

        if (detail is null || !detail.IsOwner)
        {
            return NotFound();
        }

        return View(detail.TodoItem);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _todoApiClient.DeleteTodoAsync(id);
        TempData["Success"] = "Todo deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleComplete(int id, string? returnAction = null)
    {
        var toggled = await _todoApiClient.ToggleTodoAsync(id);

        if (!toggled)
        {
            return NotFound();
        }

        if (returnAction == nameof(Details))
        {
            return RedirectToAction(nameof(Details), new { id });
        }

        return RedirectToAction(nameof(Index));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
}
