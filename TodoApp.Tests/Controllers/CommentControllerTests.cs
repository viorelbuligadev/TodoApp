using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Tests.Builders;

namespace TodoApp.Tests.Controllers;

public class CommentControllerTests
{
    [Fact]
    public async Task Add_ValidBody_CallsApiClientAndRedirectsToDetails()
    {
        var builder = new CommentControllerBuilder();
        builder.CommentApiClient.Setup(a => a.AddCommentAsync(5, "Hello", null)).ReturnsAsync(true);

        var result = await builder.Build().Add(todoItemId: 5, body: "Hello");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Todo", redirect.ControllerName);
        Assert.Equal(5, redirect.RouteValues!["id"]);
        builder.CommentApiClient.Verify(a => a.AddCommentAsync(5, "Hello", null), Times.Once);
    }

    [Fact]
    public async Task Add_TrimsBody_BeforePassingToApiClient()
    {
        var builder = new CommentControllerBuilder();
        builder.CommentApiClient.Setup(a => a.AddCommentAsync(5, "Hello", null)).ReturnsAsync(true);

        await builder.Build().Add(todoItemId: 5, body: "  Hello  ");

        builder.CommentApiClient.Verify(a => a.AddCommentAsync(5, "Hello", null), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Add_EmptyBody_SkipsApiClientAndRedirects(string? body)
    {
        var builder = new CommentControllerBuilder();

        var result = await builder.Build().Add(todoItemId: 5, body: body!);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        builder.CommentApiClient.Verify(a => a.AddCommentAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>()), Times.Never);
    }

    [Fact]
    public async Task Delete_CallsApiClientAndRedirectsToDetails()
    {
        var builder = new CommentControllerBuilder();
        builder.CommentApiClient.Setup(a => a.DeleteCommentAsync(3)).ReturnsAsync(true);

        var result = await builder.Build().Delete(id: 3, todoItemId: 5);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Todo", redirect.ControllerName);
        Assert.Equal(5, redirect.RouteValues!["id"]);
        builder.CommentApiClient.Verify(a => a.DeleteCommentAsync(3), Times.Once);
    }

    [Fact]
    public async Task Add_WithParentCommentId_PassesParentToApiClient()
    {
        var builder = new CommentControllerBuilder();
        builder.CommentApiClient.Setup(a => a.AddCommentAsync(5, "Reply", 10)).ReturnsAsync(true);

        await builder.Build().Add(todoItemId: 5, body: "Reply", parentCommentId: 10);

        builder.CommentApiClient.Verify(a => a.AddCommentAsync(5, "Reply", 10), Times.Once);
    }
}
