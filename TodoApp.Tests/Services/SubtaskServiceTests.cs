using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Services;

public class SubtaskServiceTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task CreateAsync_PassesRequestFieldsToRepository()
    {
        var builder = new SubtaskServiceBuilder();
        var request = new CreateSubtaskRequest { TodoItemId = 5, Title = "Step 1" };
        builder.Repository
            .Setup(r => r.CreateAsync(5, "Step 1", UserId))
            .ReturnsAsync(new Subtask { Id = 1, Title = "Step 1", TodoItemId = 5 });

        var result = await builder.Build().CreateAsync(request, UserId);

        Assert.NotNull(result);
        Assert.Equal("Step 1", result!.Title);
        builder.Repository.Verify(r => r.CreateAsync(5, "Step 1", UserId), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ParentNotOwnedByUser_ReturnsNull()
    {
        var builder = new SubtaskServiceBuilder();
        var request = new CreateSubtaskRequest { TodoItemId = 99, Title = "Step" };
        builder.Repository.Setup(r => r.CreateAsync(99, "Step", UserId)).ReturnsAsync((Subtask?)null);

        var result = await builder.Build().CreateAsync(request, UserId);

        Assert.Null(result);
    }

    [Fact]
    public async Task ToggleAsync_DelegatesToRepository()
    {
        var builder = new SubtaskServiceBuilder();
        builder.Repository.Setup(r => r.ToggleAsync(3, UserId)).ReturnsAsync(true);

        var result = await builder.Build().ToggleAsync(3, UserId);

        Assert.True(result);
        builder.Repository.Verify(r => r.ToggleAsync(3, UserId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DelegatesToRepository()
    {
        var builder = new SubtaskServiceBuilder();
        builder.Repository.Setup(r => r.DeleteAsync(3, UserId)).ReturnsAsync(true);

        var result = await builder.Build().DeleteAsync(3, UserId);

        Assert.True(result);
        builder.Repository.Verify(r => r.DeleteAsync(3, UserId), Times.Once);
    }
}
