using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Services;

public class ShareServiceTests
{
    private const string OwnerId = "owner-1";
    private const string SharedUserId = "shared-1";

    [Fact]
    public async Task ShareAsync_DelegatesToRepository()
    {
        var builder = new ShareServiceBuilder();
        builder.Repository
            .Setup(r => r.ShareAsync(1, OwnerId, "user@example.com", AccessLevel.Edit))
            .ReturnsAsync(ShareResult.Success);

        var result = await builder.Build().ShareAsync(1, OwnerId, "user@example.com", AccessLevel.Edit);

        Assert.Equal(ShareResult.Success, result);
        builder.Repository.Verify(r => r.ShareAsync(1, OwnerId, "user@example.com", AccessLevel.Edit), Times.Once);
    }

    [Fact]
    public async Task UnshareAsync_DelegatesToRepository()
    {
        var builder = new ShareServiceBuilder();
        builder.Repository.Setup(r => r.UnshareAsync(1, OwnerId, SharedUserId)).ReturnsAsync(true);

        var result = await builder.Build().UnshareAsync(1, OwnerId, SharedUserId);

        Assert.True(result);
        builder.Repository.Verify(r => r.UnshareAsync(1, OwnerId, SharedUserId), Times.Once);
    }

    [Fact]
    public async Task GetSharesForItemAsync_DelegatesToRepository()
    {
        var builder = new ShareServiceBuilder();
        var shares = new[] { new TodoItemShare { Id = 1 } };
        builder.Repository.Setup(r => r.GetSharesForItemAsync(1, OwnerId)).ReturnsAsync(shares);

        var result = await builder.Build().GetSharesForItemAsync(1, OwnerId);

        Assert.Single(result);
        builder.Repository.Verify(r => r.GetSharesForItemAsync(1, OwnerId), Times.Once);
    }

    [Fact]
    public async Task GetSharedWithMeAsync_DelegatesToRepository()
    {
        var builder = new ShareServiceBuilder();
        var shares = new[] { new TodoItemShare { Id = 1 } };
        builder.Repository.Setup(r => r.GetSharedWithMeAsync(SharedUserId)).ReturnsAsync(shares);

        var result = await builder.Build().GetSharedWithMeAsync(SharedUserId);

        Assert.Single(result);
        builder.Repository.Verify(r => r.GetSharedWithMeAsync(SharedUserId), Times.Once);
    }

    [Fact]
    public async Task GetShareAsync_DelegatesToRepository()
    {
        var builder = new ShareServiceBuilder();
        var share = new TodoItemShare { Id = 1, AccessLevel = AccessLevel.Edit };
        builder.Repository.Setup(r => r.GetShareAsync(1, SharedUserId)).ReturnsAsync(share);

        var result = await builder.Build().GetShareAsync(1, SharedUserId);

        Assert.NotNull(result);
        Assert.Equal(AccessLevel.Edit, result!.AccessLevel);
        builder.Repository.Verify(r => r.GetShareAsync(1, SharedUserId), Times.Once);
    }

    [Fact]
    public async Task ToggleCompleteAsync_DelegatesToRepository()
    {
        var builder = new ShareServiceBuilder();
        builder.Repository.Setup(r => r.ToggleCompleteAsync(1, SharedUserId)).ReturnsAsync(true);

        var result = await builder.Build().ToggleCompleteAsync(1, SharedUserId);

        Assert.True(result);
        builder.Repository.Verify(r => r.ToggleCompleteAsync(1, SharedUserId), Times.Once);
    }
}
