using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Api.Dto;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Controllers;

public class TodosApiControllerTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task GetAll_ReturnsOkWithDtos()
    {
        var builder = new TodosApiControllerBuilder();
        var items = new List<TodoItem>
        {
            new() { Id = 1, Title = "A", UserId = UserId },
            new() { Id = 2, Title = "B", UserId = UserId }
        };
        builder.TodoService.Setup(s => s.GetAllAsync(UserId, TodoFilter.All, false, null))
            .ReturnsAsync(items);

        var result = await builder.Build().GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsAssignableFrom<IEnumerable<TodoDto>>(ok.Value);
        Assert.Equal(2, dtos.Count());
    }

    [Fact]
    public async Task GetById_OwnedTodo_ReturnsOkWithDetail()
    {
        var builder = new TodosApiControllerBuilder();
        var item = new TodoItem { Id = 5, Title = "T", UserId = UserId };
        builder.TodoService.Setup(s => s.GetByIdAsync(5, UserId)).ReturnsAsync(item);

        var result = await builder.Build().GetById(5);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<TodoDetailDto>(ok.Value);
        Assert.Equal(5, dto.Id);
    }

    [Fact]
    public async Task GetById_NotFoundAndNoShare_ReturnsNotFound()
    {
        var builder = new TodosApiControllerBuilder();
        builder.TodoService.Setup(s => s.GetByIdAsync(99, UserId)).ReturnsAsync((TodoItem?)null);
        builder.ShareService.Setup(s => s.GetShareAsync(99, UserId)).ReturnsAsync((TodoItemShare?)null);

        var result = await builder.Build().GetById(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreated()
    {
        var builder = new TodosApiControllerBuilder();
        var created = new TodoItem { Id = 10, Title = "New", UserId = UserId };
        builder.TodoService.Setup(s => s.CreateAsync(It.IsAny<CreateTodoRequest>(), UserId))
            .ReturnsAsync(created);

        var result = await builder.Build().Create(new CreateTodoApiRequest { Title = "New" });

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var dto = Assert.IsType<TodoDto>(createdResult.Value);
        Assert.Equal(10, dto.Id);
    }

    [Fact]
    public async Task Update_ExistingTodo_ReturnsOk()
    {
        var builder = new TodosApiControllerBuilder();
        var updated = new TodoItem { Id = 1, Title = "Updated", UserId = UserId };
        builder.TodoService.Setup(s => s.UpdateAsync(1, It.IsAny<UpdateTodoRequest>(), UserId))
            .ReturnsAsync(updated);

        var result = await builder.Build().Update(1, new UpdateTodoApiRequest { Title = "Updated" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<TodoDto>(ok.Value);
        Assert.Equal("Updated", dto.Title);
    }

    [Fact]
    public async Task Update_NotFound_ReturnsNotFound()
    {
        var builder = new TodosApiControllerBuilder();
        builder.TodoService.Setup(s => s.UpdateAsync(99, It.IsAny<UpdateTodoRequest>(), UserId))
            .ReturnsAsync((TodoItem?)null);

        var result = await builder.Build().Update(99, new UpdateTodoApiRequest { Title = "X" });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingTodo_ReturnsNoContent()
    {
        var builder = new TodosApiControllerBuilder();
        builder.TodoService.Setup(s => s.DeleteAsync(1, UserId)).ReturnsAsync(true);

        var result = await builder.Build().Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_NotFound_ReturnsNotFound()
    {
        var builder = new TodosApiControllerBuilder();
        builder.TodoService.Setup(s => s.DeleteAsync(99, UserId)).ReturnsAsync(false);

        var result = await builder.Build().Delete(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Toggle_OwnTodo_ReturnsNoContent()
    {
        var builder = new TodosApiControllerBuilder();
        builder.TodoService.Setup(s => s.ToggleCompleteAsync(1, UserId)).ReturnsAsync(true);

        var result = await builder.Build().Toggle(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Toggle_SharedTodo_ReturnsNoContent()
    {
        var builder = new TodosApiControllerBuilder();
        builder.TodoService.Setup(s => s.ToggleCompleteAsync(1, UserId)).ReturnsAsync(false);
        builder.ShareService.Setup(s => s.ToggleCompleteAsync(1, UserId)).ReturnsAsync(true);

        var result = await builder.Build().Toggle(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Toggle_NoAccess_ReturnsNotFound()
    {
        var builder = new TodosApiControllerBuilder();
        builder.TodoService.Setup(s => s.ToggleCompleteAsync(99, UserId)).ReturnsAsync(false);
        builder.ShareService.Setup(s => s.ToggleCompleteAsync(99, UserId)).ReturnsAsync(false);

        var result = await builder.Build().Toggle(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetShared_ReturnsOkWithDtos()
    {
        var builder = new TodosApiControllerBuilder();
        var item = new TodoItem { Id = 3, Title = "Shared", UserId = "owner-1" };
        var shares = new List<TodoItemShare>
        {
            new() { TodoItem = item, AccessLevel = AccessLevel.ReadOnly, SharedWithUserId = UserId }
        };
        builder.ShareService.Setup(s => s.GetSharedWithMeAsync(UserId)).ReturnsAsync(shares);

        var result = await builder.Build().GetShared();

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsAssignableFrom<IEnumerable<SharedTodoDto>>(ok.Value);
        Assert.Single(dtos);
    }
}
