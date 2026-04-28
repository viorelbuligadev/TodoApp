using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Repositories;

public class SubtaskRepositoryTests
{
    private const string UserId = "user-1";
    private const string OtherUserId = "user-2";

    [Fact]
    public async Task CreateAsync_PersistsSubtaskUnderCorrectParent()
    {
        var parent = new TodoItem { Title = "Parent", UserId = UserId };
        await using var builder = new SubtaskRepositoryBuilder(nameof(CreateAsync_PersistsSubtaskUnderCorrectParent))
            .WithTodoItem(parent);
        var repo = builder.Build();

        var result = await repo.CreateAsync(parent.Id, "Step 1", UserId);

        Assert.NotNull(result);
        Assert.Equal("Step 1", result!.Title);
        Assert.False(result.IsCompleted);
        Assert.Equal(parent.Id, result.TodoItemId);
        Assert.Equal(1, builder.Context.Subtasks.Count());
    }

    [Fact]
    public async Task CreateAsync_AssignsIncrementalOrder()
    {
        var parent = new TodoItem { Title = "Parent", UserId = UserId };
        await using var builder = new SubtaskRepositoryBuilder(nameof(CreateAsync_AssignsIncrementalOrder))
            .WithTodoItem(parent)
            .WithSubtask(new Subtask { Title = "First", Order = 1, TodoItemId = parent.Id });
        var repo = builder.Build();

        var result = await repo.CreateAsync(parent.Id, "Second", UserId);

        Assert.NotNull(result);
        Assert.Equal(2, result!.Order);
    }

    [Fact]
    public async Task CreateAsync_OtherUsersParent_ReturnsNull()
    {
        var parent = new TodoItem { Title = "Not mine", UserId = OtherUserId };
        await using var builder = new SubtaskRepositoryBuilder(nameof(CreateAsync_OtherUsersParent_ReturnsNull))
            .WithTodoItem(parent);
        var repo = builder.Build();

        var result = await repo.CreateAsync(parent.Id, "Step", UserId);

        Assert.Null(result);
        Assert.Equal(0, builder.Context.Subtasks.Count());
    }

    [Fact]
    public async Task ToggleAsync_FlipsIsCompleted()
    {
        var parent = new TodoItem { Title = "Parent", UserId = UserId };
        await using var builder = new SubtaskRepositoryBuilder(nameof(ToggleAsync_FlipsIsCompleted))
            .WithTodoItem(parent);
        var subtask = new Subtask { Title = "Step", IsCompleted = false, Order = 1, TodoItemId = parent.Id };
        builder.WithSubtask(subtask);
        var repo = builder.Build();

        var result = await repo.ToggleAsync(subtask.Id, UserId);

        Assert.True(result);
        Assert.True(builder.Context.Subtasks.First().IsCompleted);
    }

    [Fact]
    public async Task ToggleAsync_OtherUsersSubtask_ReturnsFalse()
    {
        var parent = new TodoItem { Title = "Not mine", UserId = OtherUserId };
        await using var builder = new SubtaskRepositoryBuilder(nameof(ToggleAsync_OtherUsersSubtask_ReturnsFalse))
            .WithTodoItem(parent);
        var subtask = new Subtask { Title = "Step", Order = 1, TodoItemId = parent.Id };
        builder.WithSubtask(subtask);
        var repo = builder.Build();

        var result = await repo.ToggleAsync(subtask.Id, UserId);

        Assert.False(result);
        Assert.False(builder.Context.Subtasks.First().IsCompleted);
    }

    [Fact]
    public async Task DeleteAsync_RemovesSubtaskAndReturnsTrue()
    {
        var parent = new TodoItem { Title = "Parent", UserId = UserId };
        await using var builder = new SubtaskRepositoryBuilder(nameof(DeleteAsync_RemovesSubtaskAndReturnsTrue))
            .WithTodoItem(parent);
        var subtask = new Subtask { Title = "Step", Order = 1, TodoItemId = parent.Id };
        builder.WithSubtask(subtask);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(subtask.Id, UserId);

        Assert.True(result);
        Assert.Equal(0, builder.Context.Subtasks.Count());
    }

    [Fact]
    public async Task DeleteAsync_OtherUsersSubtask_ReturnsFalse()
    {
        var parent = new TodoItem { Title = "Not mine", UserId = OtherUserId };
        await using var builder = new SubtaskRepositoryBuilder(nameof(DeleteAsync_OtherUsersSubtask_ReturnsFalse))
            .WithTodoItem(parent);
        var subtask = new Subtask { Title = "Step", Order = 1, TodoItemId = parent.Id };
        builder.WithSubtask(subtask);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(subtask.Id, UserId);

        Assert.False(result);
        Assert.Equal(1, builder.Context.Subtasks.Count());
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        await using var builder = new SubtaskRepositoryBuilder(nameof(DeleteAsync_NonExistingId_ReturnsFalse));
        var repo = builder.Build();

        var result = await repo.DeleteAsync(999, UserId);

        Assert.False(result);
    }
}
