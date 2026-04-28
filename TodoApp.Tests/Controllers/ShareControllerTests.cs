using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Web.Models;

namespace TodoApp.Tests.Controllers;

public class ShareControllerTests
{
    [Fact]
    public async Task Add_Success_RedirectsToDetails()
    {
        var builder = new ShareControllerBuilder();
        builder.ShareApiClient
            .Setup(a => a.AddShareAsync(5, "other@example.com", AccessLevel.ReadOnly))
            .ReturnsAsync(ShareResult.Success);

        var result = await builder.Build().Add(todoItemId: 5, email: "other@example.com", accessLevel: AccessLevel.ReadOnly);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Todo", redirect.ControllerName);
        Assert.Equal(5, redirect.RouteValues!["id"]);
    }

    [Fact]
    public async Task Add_TrimsEmail_BeforePassingToApiClient()
    {
        var builder = new ShareControllerBuilder();
        builder.ShareApiClient
            .Setup(a => a.AddShareAsync(5, "other@example.com", AccessLevel.Edit))
            .ReturnsAsync(ShareResult.Success);

        await builder.Build().Add(todoItemId: 5, email: "  other@example.com  ", accessLevel: AccessLevel.Edit);

        builder.ShareApiClient.Verify(a => a.AddShareAsync(5, "other@example.com", AccessLevel.Edit), Times.Once);
    }

    [Fact]
    public async Task Add_UserNotFound_SetsTempDataMessage()
    {
        var builder = new ShareControllerBuilder();
        builder.ShareApiClient
            .Setup(a => a.AddShareAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessLevel>()))
            .ReturnsAsync(ShareResult.UserNotFound);
        var controller = builder.Build();

        await controller.Add(todoItemId: 5, email: "nobody@example.com", accessLevel: AccessLevel.ReadOnly);

        Assert.NotNull(controller.TempData["ShareMessage"]);
    }

    [Fact]
    public async Task Add_AlreadyShared_SetsTempDataMessage()
    {
        var builder = new ShareControllerBuilder();
        builder.ShareApiClient
            .Setup(a => a.AddShareAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessLevel>()))
            .ReturnsAsync(ShareResult.AlreadyShared);
        var controller = builder.Build();

        await controller.Add(todoItemId: 5, email: "other@example.com", accessLevel: AccessLevel.ReadOnly);

        Assert.NotNull(controller.TempData["ShareMessage"]);
    }

    [Fact]
    public async Task Remove_CallsApiClientAndRedirectsToDetails()
    {
        var builder = new ShareControllerBuilder();
        builder.ShareApiClient.Setup(a => a.RemoveShareAsync(5, "shared-user-id")).ReturnsAsync(true);

        var result = await builder.Build().Remove(todoItemId: 5, sharedWithUserId: "shared-user-id");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Todo", redirect.ControllerName);
        Assert.Equal(5, redirect.RouteValues!["id"]);
        builder.ShareApiClient.Verify(a => a.RemoveShareAsync(5, "shared-user-id"), Times.Once);
    }
}
