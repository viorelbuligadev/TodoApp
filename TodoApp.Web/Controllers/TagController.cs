using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Web.Services;

namespace TodoApp.Web.Controllers;

[Authorize]
public class TagController : Controller
{
    private readonly ITagApiClient _tagApiClient;

    public TagController(ITagApiClient tagApiClient)
    {
        _tagApiClient = tagApiClient;
    }

    public async Task<IActionResult> Index()
    {
        var tags = await _tagApiClient.GetAllTagsAsync();
        return View(tags);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Tag name is required.";
            return RedirectToAction(nameof(Index));
        }

        await _tagApiClient.CreateTagAsync(name.Trim());
        TempData["Success"] = $"Tag \"{name.Trim()}\" created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _tagApiClient.DeleteTagAsync(id);
        TempData["Success"] = "Tag deleted.";
        return RedirectToAction(nameof(Index));
    }
}
