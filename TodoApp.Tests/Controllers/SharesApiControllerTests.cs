using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Api.Dto;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Controllers;

public class SharesApiControllerTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task GetAll_ReturnsOkWithShares()
    {
        var builder = new SharesApiControllerBuilder();
        var user = new ApplicationUser { Id = "u2", Email = "friend@test.com" };
        var shares = new List<TodoItemShare>
        {
            new() { SharedWithUserId = "u2", SharedWithUser = user, AccessLevel = AccessLevel.ReadOnly, SharedAt = DateTime.UtcNow }
        };
        builder.ShareService.Setup(s => s.GetSharesForItemAsync(1, UserId)).ReturnsAsync(shares);

        var result = await builder.Build().GetAll(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dtos = Assert.IsAssignableFrom<IEnumerable<ShareDto>>(ok.Value);
        Assert.Single(dtos);
    }

    [Fact]
    public async Task Add_Success_ReturnsNoContent()
    {
        var builder = new SharesApiControllerBuilder();
        builder.ShareService.Setup(s => s.ShareAsync(1, UserId, "friend@test.com", AccessLevel.ReadOnly))
            .ReturnsAsync(ShareResult.Success);

        var result = await builder.Build().Add(1, new AddShareRequest { Email = "friend@test.com" });

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Add_UserNotFound_ReturnsNotFound()
    {
        var builder = new SharesApiControllerBuilder();
        builder.ShareService.Setup(s => s.ShareAsync(1, UserId, It.IsAny<string>(), It.IsAny<AccessLevel>()))
            .ReturnsAsync(ShareResult.UserNotFound);

        var result = await builder.Build().Add(1, new AddShareRequest { Email = "ghost@test.com" });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Add_AlreadyShared_ReturnsConflict()
    {
        var builder = new SharesApiControllerBuilder();
        builder.ShareService.Setup(s => s.ShareAsync(1, UserId, It.IsAny<string>(), It.IsAny<AccessLevel>()))
            .ReturnsAsync(ShareResult.AlreadyShared);

        var result = await builder.Build().Add(1, new AddShareRequest { Email = "already@test.com" });

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Add_NotOwner_ReturnsForbid()
    {
        var builder = new SharesApiControllerBuilder();
        builder.ShareService.Setup(s => s.ShareAsync(1, UserId, It.IsAny<string>(), It.IsAny<AccessLevel>()))
            .ReturnsAsync(ShareResult.NotOwner);

        var result = await builder.Build().Add(1, new AddShareRequest { Email = "x@test.com" });

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task Remove_Valid_ReturnsNoContent()
    {
        var builder = new SharesApiControllerBuilder();
        builder.ShareService.Setup(s => s.UnshareAsync(1, UserId, "u2")).ReturnsAsync(true);

        var result = await builder.Build().Remove(1, "u2");

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Remove_NotFound_ReturnsNotFound()
    {
        var builder = new SharesApiControllerBuilder();
        builder.ShareService.Setup(s => s.UnshareAsync(1, UserId, "u99")).ReturnsAsync(false);

        var result = await builder.Build().Remove(1, "u99");

        Assert.IsType<NotFoundResult>(result);
    }
}
