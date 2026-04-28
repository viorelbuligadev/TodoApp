using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Api.Dto;
using TodoApp.Api.Models;
using TodoApp.Api.Services;

namespace TodoApp.Api.Controllers;

[ApiController]
[Route("api/todos/{todoId:int}/shares")]
[Authorize]
public class SharesController : ControllerBase
{
    private readonly IShareService _shareService;

    public SharesController(IShareService shareService)
    {
        _shareService = shareService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetAll(int todoId)
    {
        var shares = await _shareService.GetSharesForItemAsync(todoId, UserId);
        return Ok(shares.Select(ShareDto.From));
    }

    [HttpPost]
    public async Task<IActionResult> Add(int todoId, [FromBody] AddShareRequest request)
    {
        var result = await _shareService.ShareAsync(todoId, UserId, request.Email.Trim(), request.AccessLevel);

        return result switch
        {
            ShareResult.Success => NoContent(),
            ShareResult.UserNotFound => NotFound(new { message = "User not found." }),
            ShareResult.AlreadyShared => Conflict(new { message = "Already shared with this user." }),
            ShareResult.NotOwner => Forbid(),
            _ => BadRequest()
        };
    }

    [HttpDelete("{sharedWithUserId}")]
    public async Task<IActionResult> Remove(int todoId, string sharedWithUserId)
    {
        var removed = await _shareService.UnshareAsync(todoId, UserId, sharedWithUserId);

        if (!removed)
        {
            return NotFound();
        }

        return NoContent();
    }
}
