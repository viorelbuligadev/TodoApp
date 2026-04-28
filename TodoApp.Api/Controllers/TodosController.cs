using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Api.Dto;
using TodoApp.Api.Models;
using TodoApp.Api.Services;

namespace TodoApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;
    private readonly IShareService _shareService;

    public TodosController(ITodoService todoService, IShareService shareService)
    {
        _todoService = todoService;
        _shareService = shareService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] TodoFilter filter = TodoFilter.All,
        [FromQuery] bool showCompleted = false,
        [FromQuery] int? tagId = null)
    {
        var todos = await _todoService.GetAllAsync(UserId, filter, showCompleted, tagId);
        return Ok(todos.Select(TodoDto.From));
    }

    [HttpGet("shared")]
    public async Task<IActionResult> GetShared()
    {
        var shares = await _shareService.GetSharedWithMeAsync(UserId);
        return Ok(shares.Select(SharedTodoDto.FromShare));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var todo = await _todoService.GetByIdAsync(id, UserId);

        if (todo is not null)
        {
            var shares = await _shareService.GetSharesForItemAsync(id, UserId);
            var dto = TodoDetailDto.FromDetail(todo);
            dto.IsOwner = true;
            dto.Shares = shares.Select(ShareDto.From).ToList();
            return Ok(dto);
        }

        var share = await _shareService.GetShareAsync(id, UserId);

        if (share is null)
        {
            return NotFound();
        }

        var sharedDto = TodoDetailDto.FromDetail(share.TodoItem);
        sharedDto.IsOwner = false;
        sharedDto.AccessLevel = share.AccessLevel.ToString();
        return Ok(sharedDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoApiRequest request)
    {
        var serviceRequest = new CreateTodoRequest
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            TagIds = request.TagIds
        };

        var todo = await _todoService.CreateAsync(serviceRequest, UserId);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, TodoDto.From(todo));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoApiRequest request)
    {
        var serviceRequest = new UpdateTodoRequest
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            IsCompleted = request.IsCompleted,
            DueDate = request.DueDate,
            TagIds = request.TagIds
        };

        var todo = await _todoService.UpdateAsync(id, serviceRequest, UserId);

        if (todo is null)
        {
            return NotFound();
        }

        return Ok(TodoDto.From(todo));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _todoService.DeleteAsync(id, UserId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id:int}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var toggled = await _todoService.ToggleCompleteAsync(id, UserId);

        if (!toggled)
        {
            var shareToggled = await _shareService.ToggleCompleteAsync(id, UserId);
            if (!shareToggled)
            {
                return NotFound();
            }
        }

        return NoContent();
    }
}
