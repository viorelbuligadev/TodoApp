using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Services;

public class TodoServiceTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task GetAllAsync_ReturnsAllItems()
    {
        var builder = new TodoServiceBuilder();
        var items = new List<TodoItem>
        {
            new() { Id = 1, Title = "Task 1", UserId = UserId },
            new() { Id = 2, Title = "Task 2", UserId = UserId }
        };
        builder.Repository.Setup(r => r.GetAllAsync(UserId, TodoFilter.All, false)).ReturnsAsync(items);

        var result = await builder.Build().GetAllAsync(UserId, TodoFilter.All);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllAsync_PassesFilterAndShowCompletedToRepository()
    {
        var builder = new TodoServiceBuilder();
        builder.Repository.Setup(r => r.GetAllAsync(UserId, TodoFilter.Today, true)).ReturnsAsync(new List<TodoItem>());

        await builder.Build().GetAllAsync(UserId, TodoFilter.Today, showCompleted: true);

        builder.Repository.Verify(r => r.GetAllAsync(UserId, TodoFilter.Today, true), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsItem()
    {
        var builder = new TodoServiceBuilder();
        var item = new TodoItem { Id = 1, Title = "Test", UserId = UserId };
        builder.Repository.Setup(r => r.GetByIdAsync(1, UserId)).ReturnsAsync(item);

        var result = await builder.Build().GetByIdAsync(1, UserId);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        var builder = new TodoServiceBuilder();
        builder.Repository.Setup(r => r.GetByIdAsync(99, UserId)).ReturnsAsync((TodoItem?)null);

        var result = await builder.Build().GetByIdAsync(99, UserId);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CallsRepositoryAndReturnsItem()
    {
        var builder = new TodoServiceBuilder();
        var request = new CreateTodoRequest { Title = "New Task", Priority = Priority.High };
        var created = new TodoItem { Id = 1, Title = "New Task", Priority = Priority.High, UserId = UserId };
        builder.Repository.Setup(r => r.CreateAsync(It.IsAny<TodoItem>(), It.IsAny<IEnumerable<int>>())).ReturnsAsync(created);

        var result = await builder.Build().CreateAsync(request, UserId);

        Assert.Equal("New Task", result.Title);
        Assert.Equal(Priority.High, result.Priority);
        builder.Repository.Verify(r => r.CreateAsync(It.Is<TodoItem>(t =>
            t.Title == "New Task" && t.Priority == Priority.High && !t.IsCompleted && t.UserId == UserId), It.IsAny<IEnumerable<int>>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithDueDate_PassesDueDateToRepository()
    {
        var builder = new TodoServiceBuilder();
        var dueDate = new DateTime(2025, 12, 31);
        var request = new CreateTodoRequest { Title = "Task", DueDate = dueDate };
        builder.Repository.Setup(r => r.CreateAsync(It.IsAny<TodoItem>(), It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(new TodoItem { Id = 1, Title = "Task", UserId = UserId });

        await builder.Build().CreateAsync(request, UserId);

        builder.Repository.Verify(r => r.CreateAsync(It.Is<TodoItem>(t => t.DueDate == dueDate), It.IsAny<IEnumerable<int>>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_SetsCreatedAtAndIsCompletedFalse()
    {
        var builder = new TodoServiceBuilder();
        var request = new CreateTodoRequest { Title = "Task" };
        TodoItem? captured = null;
        builder.Repository.Setup(r => r.CreateAsync(It.IsAny<TodoItem>(), It.IsAny<IEnumerable<int>>()))
            .Callback<TodoItem, IEnumerable<int>>((t, _) => captured = t)
            .ReturnsAsync(new TodoItem { Id = 1, Title = "Task", UserId = UserId });

        await builder.Build().CreateAsync(request, UserId);

        Assert.NotNull(captured);
        Assert.False(captured!.IsCompleted);
        Assert.Equal(UserId, captured.UserId);
        Assert.True(captured.CreatedAt > DateTime.UtcNow.AddSeconds(-5));
    }

    [Fact]
    public async Task UpdateAsync_ExistingId_ReturnsUpdatedItem()
    {
        var builder = new TodoServiceBuilder();
        var request = new UpdateTodoRequest { Title = "Updated", IsCompleted = true, Priority = Priority.Low };
        var updated = new TodoItem { Id = 5, Title = "Updated", IsCompleted = true, UserId = UserId };
        builder.Repository.Setup(r => r.UpdateAsync(It.IsAny<TodoItem>(), UserId, It.IsAny<IEnumerable<int>>())).ReturnsAsync(updated);

        var result = await builder.Build().UpdateAsync(5, request, UserId);

        Assert.NotNull(result);
        Assert.Equal("Updated", result!.Title);
        builder.Repository.Verify(r => r.UpdateAsync(It.Is<TodoItem>(t => t.Id == 5), UserId, It.IsAny<IEnumerable<int>>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithDueDate_PassesDueDateToRepository()
    {
        var builder = new TodoServiceBuilder();
        var dueDate = new DateTime(2025, 6, 15);
        var request = new UpdateTodoRequest { Title = "Task", DueDate = dueDate };
        builder.Repository.Setup(r => r.UpdateAsync(It.IsAny<TodoItem>(), UserId, It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(new TodoItem { Id = 1, Title = "Task", UserId = UserId });

        await builder.Build().UpdateAsync(1, request, UserId);

        builder.Repository.Verify(r => r.UpdateAsync(It.Is<TodoItem>(t => t.DueDate == dueDate), UserId, It.IsAny<IEnumerable<int>>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ReturnsNull()
    {
        var builder = new TodoServiceBuilder();
        builder.Repository.Setup(r => r.UpdateAsync(It.IsAny<TodoItem>(), UserId, It.IsAny<IEnumerable<int>>())).ReturnsAsync((TodoItem?)null);

        var result = await builder.Build().UpdateAsync(99, new UpdateTodoRequest { Title = "X" }, UserId);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_ReturnsTrue()
    {
        var builder = new TodoServiceBuilder();
        builder.Repository.Setup(r => r.DeleteAsync(1, UserId)).ReturnsAsync(true);

        var result = await builder.Build().DeleteAsync(1, UserId);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        var builder = new TodoServiceBuilder();
        builder.Repository.Setup(r => r.DeleteAsync(99, UserId)).ReturnsAsync(false);

        var result = await builder.Build().DeleteAsync(99, UserId);

        Assert.False(result);
    }

    [Fact]
    public async Task ToggleCompleteAsync_ExistingItem_TogglesCompletion()
    {
        var builder = new TodoServiceBuilder();
        var item = new TodoItem { Id = 1, Title = "Task", IsCompleted = false, UserId = UserId };
        builder.Repository.Setup(r => r.GetByIdAsync(1, UserId)).ReturnsAsync(item);
        builder.Repository.Setup(r => r.UpdateAsync(It.IsAny<TodoItem>(), UserId, It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(new TodoItem { Id = 1, IsCompleted = true, UserId = UserId });

        var result = await builder.Build().ToggleCompleteAsync(1, UserId);

        Assert.True(result);
        builder.Repository.Verify(r => r.UpdateAsync(It.Is<TodoItem>(t => t.IsCompleted == true), UserId, It.IsAny<IEnumerable<int>>()), Times.Once);
    }

    [Fact]
    public async Task ToggleCompleteAsync_PreservesDueDate()
    {
        var builder = new TodoServiceBuilder();
        var dueDate = new DateTime(2025, 9, 1);
        var item = new TodoItem { Id = 1, Title = "Task", IsCompleted = false, DueDate = dueDate, UserId = UserId };
        builder.Repository.Setup(r => r.GetByIdAsync(1, UserId)).ReturnsAsync(item);
        builder.Repository.Setup(r => r.UpdateAsync(It.IsAny<TodoItem>(), UserId, It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(new TodoItem { Id = 1, IsCompleted = true, UserId = UserId });

        await builder.Build().ToggleCompleteAsync(1, UserId);

        builder.Repository.Verify(r => r.UpdateAsync(It.Is<TodoItem>(t => t.DueDate == dueDate), UserId, It.IsAny<IEnumerable<int>>()), Times.Once);
    }

    [Fact]
    public async Task ToggleCompleteAsync_NonExistingId_ReturnsFalse()
    {
        var builder = new TodoServiceBuilder();
        builder.Repository.Setup(r => r.GetByIdAsync(99, UserId)).ReturnsAsync((TodoItem?)null);

        var result = await builder.Build().ToggleCompleteAsync(99, UserId);

        Assert.False(result);
    }
}
