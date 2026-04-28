using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Api.Dto;
using TodoApp.Api.Services;

namespace TodoApp.Api.Controllers;

[ApiController]
[Authorize]
public class SubtasksController : ControllerBase
{
    private readonly ISubtaskService _subtaskService;

    public SubtasksController(ISubtaskService subtaskService)
    {
        _subtaskService = subtaskService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("api/todos/{todoId:int}/subtasks")]
    public async Task<IActionResult> Create(int todoId, [FromBody] CreateSubtaskApiRequest request)
    {
        var serviceRequest = new CreateSubtaskRequest
        {
            TodoItemId = todoId,
            Title = request.Title
        };

        var subtask = await _subtaskService.CreateAsync(serviceRequest, UserId);

        if (subtask is null)
        {
            return NotFound();
        }

        return CreatedAtAction(null, SubtaskDto.From(subtask));
    }

    [HttpPost("api/subtasks/{id:int}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var toggled = await _subtaskService.ToggleAsync(id, UserId);

        if (!toggled)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("api/subtasks/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _subtaskService.DeleteAsync(id, UserId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
