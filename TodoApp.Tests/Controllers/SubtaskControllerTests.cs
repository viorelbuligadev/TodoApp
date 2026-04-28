using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Tests.Builders;

namespace TodoApp.Tests.Controllers;

public class SubtaskControllerTests
{
    [Fact]
    public async Task Create_ValidTitle_CallsApiClientAndRedirectsToDetails()
    {
        var builder = new SubtaskControllerBuilder();
        builder.SubtaskApiClient.Setup(a => a.CreateSubtaskAsync(5, "Step 1")).ReturnsAsync(true);

        var result = await builder.Build().Create(todoItemId: 5, title: "Step 1");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Todo", redirect.ControllerName);
        Assert.Equal(5, redirect.RouteValues!["id"]);
        builder.SubtaskApiClient.Verify(a => a.CreateSubtaskAsync(5, "Step 1"), Times.Once);
    }

    [Fact]
    public async Task Create_ValidTitle_TrimsAndPassesToApiClient()
    {
        var builder = new SubtaskControllerBuilder();
        builder.SubtaskApiClient.Setup(a => a.CreateSubtaskAsync(5, "Step 1")).ReturnsAsync(true);

        await builder.Build().Create(todoItemId: 5, title: "  Step 1  ");

        builder.SubtaskApiClient.Verify(a => a.CreateSubtaskAsync(5, "Step 1"), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_EmptyTitle_SkipsApiClientAndRedirects(string? title)
    {
        var builder = new SubtaskControllerBuilder();

        var result = await builder.Build().Create(todoItemId: 5, title: title!);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        builder.SubtaskApiClient.Verify(a => a.CreateSubtaskAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Toggle_CallsApiClientAndRedirectsToDetails()
    {
        var builder = new SubtaskControllerBuilder();
        builder.SubtaskApiClient.Setup(a => a.ToggleSubtaskAsync(3)).ReturnsAsync(true);

        var result = await builder.Build().Toggle(id: 3, todoItemId: 5);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal(5, redirect.RouteValues!["id"]);
        builder.SubtaskApiClient.Verify(a => a.ToggleSubtaskAsync(3), Times.Once);
    }

    [Fact]
    public async Task Delete_CallsApiClientAndRedirectsToDetails()
    {
        var builder = new SubtaskControllerBuilder();
        builder.SubtaskApiClient.Setup(a => a.DeleteSubtaskAsync(3)).ReturnsAsync(true);

        var result = await builder.Build().Delete(id: 3, todoItemId: 5);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal(5, redirect.RouteValues!["id"]);
        builder.SubtaskApiClient.Verify(a => a.DeleteSubtaskAsync(3), Times.Once);
    }
}
