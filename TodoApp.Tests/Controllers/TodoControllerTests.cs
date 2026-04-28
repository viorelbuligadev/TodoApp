using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Web.Controllers;
using TodoApp.Web.Models;
using TodoApp.Web.Services;

namespace TodoApp.Tests.Controllers;

public class TodoControllerTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task Index_DefaultFilter_ReturnsTodayItemsWithCompletedHidden()
    {
        var builder = new TodoControllerBuilder();
        var items = new List<TodoItem>
        {
            new() { Id = 1, Title = "A", UserId = UserId },
            new() { Id = 2, Title = "B", UserId = UserId }
        };
        builder.TodoApiClient.Setup(a => a.GetAllTodosAsync(TodoFilter.Today, false, null)).ReturnsAsync(items);
        builder.TagApiClient.Setup(a => a.GetAllTagsAsync()).ReturnsAsync(new List<Tag>());

        var result = await builder.Build().Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<TodoItem>>(view.Model);
        Assert.Equal(2, model.Count());
        Assert.Equal(TodoFilter.Today, view.ViewData["Filter"]);
        Assert.Equal(false, view.ViewData["ShowCompleted"]);
    }

    [Theory]
    [InlineData(TodoFilter.Today)]
    [InlineData(TodoFilter.Week)]
    [InlineData(TodoFilter.Month)]
    [InlineData(TodoFilter.All)]
    public async Task Index_PassesFilterToApiClientAndView(TodoFilter filter)
    {
        var builder = new TodoControllerBuilder();
        builder.TodoApiClient.Setup(a => a.GetAllTodosAsync(filter, false, null)).ReturnsAsync(new List<TodoItem>());
        builder.TagApiClient.Setup(a => a.GetAllTagsAsync()).ReturnsAsync(new List<Tag>());

        var result = await builder.Build().Index(filter);

        builder.TodoApiClient.Verify(a => a.GetAllTodosAsync(filter, false, null), Times.Once);
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(filter, view.ViewData["Filter"]);
    }

    [Fact]
    public async Task Index_ShowCompleted_True_PassesToApiClient()
    {
        var builder = new TodoControllerBuilder();
        builder.TodoApiClient.Setup(a => a.GetAllTodosAsync(TodoFilter.Today, true, null)).ReturnsAsync(new List<TodoItem>());
        builder.TagApiClient.Setup(a => a.GetAllTagsAsync()).ReturnsAsync(new List<Tag>());

        var result = await builder.Build().Index(TodoFilter.Today, showCompleted: true);

        builder.TodoApiClient.Verify(a => a.GetAllTodosAsync(TodoFilter.Today, true, null), Times.Once);
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(true, view.ViewData["ShowCompleted"]);
    }

    [Fact]
    public async Task Create_Get_ReturnsEmptyForm()
    {
        var builder = new TodoControllerBuilder();
        builder.TagApiClient.Setup(a => a.GetAllTagsAsync()).ReturnsAsync(new List<Tag>());

        var result = await builder.Build().Create();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<TodoItemViewModel>(view.Model);
        Assert.Equal(string.Empty, model.Title);
    }

    [Fact]
    public async Task Create_Post_ValidModel_RedirectsToIndex()
    {
        var builder = new TodoControllerBuilder();
        var model = new TodoItemViewModel { Title = "New Task" };
        builder.TodoApiClient
            .Setup(a => a.CreateTodoAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<Priority>(), It.IsAny<DateTime?>(), It.IsAny<List<int>>()))
            .ReturnsAsync(new TodoItem { Id = 1, Title = "New Task", UserId = UserId });

        var result = await builder.Build().Create(model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TodoController.Index), redirect.ActionName);
    }

    [Fact]
    public async Task Create_Post_ValidModel_PassesTitleToApiClient()
    {
        var builder = new TodoControllerBuilder();
        var model = new TodoItemViewModel { Title = "Task", Description = "Desc", Priority = Priority.High };
        builder.TodoApiClient
            .Setup(a => a.CreateTodoAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<Priority>(), It.IsAny<DateTime?>(), It.IsAny<List<int>>()))
            .ReturnsAsync(new TodoItem { Id = 1, UserId = UserId });

        await builder.Build().Create(model);

        builder.TodoApiClient.Verify(a => a.CreateTodoAsync("Task", "Desc", Priority.High, It.IsAny<DateTime?>(), It.IsAny<List<int>>()), Times.Once);
    }

    [Fact]
    public async Task Create_Post_InvalidModel_ReturnsViewWithModel()
    {
        var builder = new TodoControllerBuilder();
        builder.TagApiClient.Setup(a => a.GetAllTagsAsync()).ReturnsAsync(new List<Tag>());
        var sut = builder.Build();
        sut.ModelState.AddModelError("Title", "Required");
        var model = new TodoItemViewModel();

        var result = await sut.Create(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, view.Model);
    }

    [Fact]
    public async Task Edit_Get_ExistingId_ReturnsViewWithModel()
    {
        var builder = new TodoControllerBuilder();
        var item = new TodoItem { Id = 3, Title = "Edit me", Priority = Priority.High, UserId = UserId };
        builder.TodoApiClient.Setup(a => a.GetTodoDetailAsync(3)).ReturnsAsync(new TodoDetailResult
        {
            TodoItem = item,
            IsOwner = true
        });
        builder.TagApiClient.Setup(a => a.GetAllTagsAsync()).ReturnsAsync(new List<Tag>());

        var result = await builder.Build().Edit(3);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<TodoItemViewModel>(view.Model);
        Assert.Equal("Edit me", model.Title);
        Assert.Equal(Priority.High, model.Priority);
    }

    [Fact]
    public async Task Edit_Get_NonExistingId_ReturnsNotFound()
    {
        var builder = new TodoControllerBuilder();
        builder.TodoApiClient.Setup(a => a.GetTodoDetailAsync(99)).ReturnsAsync((TodoDetailResult?)null);

        var result = await builder.Build().Edit(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_Get_NotOwner_ReturnsNotFound()
    {
        var builder = new TodoControllerBuilder();
        builder.TodoApiClient.Setup(a => a.GetTodoDetailAsync(3)).ReturnsAsync(new TodoDetailResult
        {
            TodoItem = new TodoItem { Id = 3, Title = "Other" },
            IsOwner = false
        });

        var result = await builder.Build().Edit(3);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_Post_ValidModel_RedirectsToIndex()
    {
        var builder = new TodoControllerBuilder();
        var model = new TodoItemViewModel { Title = "Updated" };
        builder.TodoApiClient
            .Setup(a => a.UpdateTodoAsync(1, It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<Priority>(), It.IsAny<bool>(), It.IsAny<DateTime?>(), It.IsAny<List<int>>()))
            .ReturnsAsync(true);

        var result = await builder.Build().Edit(1, model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TodoController.Index), redirect.ActionName);
    }

    [Fact]
    public async Task Edit_Post_NotFound_ReturnsNotFound()
    {
        var builder = new TodoControllerBuilder();
        var model = new TodoItemViewModel { Title = "X" };
        builder.TodoApiClient
            .Setup(a => a.UpdateTodoAsync(99, It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<Priority>(), It.IsAny<bool>(), It.IsAny<DateTime?>(), It.IsAny<List<int>>()))
            .ReturnsAsync(false);

        var result = await builder.Build().Edit(99, model);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ExistingId_ReturnsView()
    {
        var builder = new TodoControllerBuilder();
        var item = new TodoItem { Id = 1, Title = "Details", UserId = UserId };
        builder.TodoApiClient.Setup(a => a.GetTodoDetailAsync(1)).ReturnsAsync(new TodoDetailResult
        {
            TodoItem = item,
            IsOwner = true
        });

        var result = await builder.Build().Details(1);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(item, view.Model);
    }

    [Fact]
    public async Task Details_NonExistingId_ReturnsNotFound()
    {
        var builder = new TodoControllerBuilder();
        builder.TodoApiClient.Setup(a => a.GetTodoDetailAsync(0)).ReturnsAsync((TodoDetailResult?)null);

        var result = await builder.Build().Details(0);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_Get_ExistingId_ReturnsConfirmView()
    {
        var builder = new TodoControllerBuilder();
        var item = new TodoItem { Id = 1, Title = "Delete me", UserId = UserId };
        builder.TodoApiClient.Setup(a => a.GetTodoDetailAsync(1)).ReturnsAsync(new TodoDetailResult
        {
            TodoItem = item,
            IsOwner = true
        });

        var result = await builder.Build().Delete(1);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(item, view.Model);
    }

    [Fact]
    public async Task DeleteConfirmed_CallsDeleteAndRedirects()
    {
        var builder = new TodoControllerBuilder();
        builder.TodoApiClient.Setup(a => a.DeleteTodoAsync(1)).ReturnsAsync(true);

        var result = await builder.Build().DeleteConfirmed(1);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TodoController.Index), redirect.ActionName);
        builder.TodoApiClient.Verify(a => a.DeleteTodoAsync(1), Times.Once);
    }

    [Fact]
    public async Task ToggleComplete_ExistingId_RedirectsToIndex()
    {
        var builder = new TodoControllerBuilder();
        builder.TodoApiClient.Setup(a => a.ToggleTodoAsync(1)).ReturnsAsync(true);

        var result = await builder.Build().ToggleComplete(1);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TodoController.Index), redirect.ActionName);
    }

    [Fact]
    public async Task ToggleComplete_NonExistingId_ReturnsNotFound()
    {
        var builder = new TodoControllerBuilder();
        builder.TodoApiClient.Setup(a => a.ToggleTodoAsync(99)).ReturnsAsync(false);

        var result = await builder.Build().ToggleComplete(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
