using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Services;

public class CommentServiceTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task AddAsync_DelegatesToRepository()
    {
        var builder = new CommentServiceBuilder();
        var comment = new Comment { Id = 1, Body = "Hello", AuthorId = UserId };
        builder.Repository.Setup(r => r.AddAsync(5, UserId, "Hello")).ReturnsAsync(comment);

        var result = await builder.Build().AddAsync(5, UserId, "Hello");

        Assert.NotNull(result);
        Assert.Equal("Hello", result!.Body);
        builder.Repository.Verify(r => r.AddAsync(5, UserId, "Hello"), Times.Once);
    }

    [Fact]
    public async Task AddAsync_NoAccess_ReturnsNull()
    {
        var builder = new CommentServiceBuilder();
        builder.Repository.Setup(r => r.AddAsync(5, UserId, "Hello")).ReturnsAsync((Comment?)null);

        var result = await builder.Build().AddAsync(5, UserId, "Hello");

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_DelegatesToRepository()
    {
        var builder = new CommentServiceBuilder();
        builder.Repository.Setup(r => r.DeleteAsync(3, UserId)).ReturnsAsync(true);

        var result = await builder.Build().DeleteAsync(3, UserId);

        Assert.True(result);
        builder.Repository.Verify(r => r.DeleteAsync(3, UserId), Times.Once);
    }

    [Fact]
    public async Task AddAsync_WithParentCommentId_PassesParentToRepository()
    {
        var builder = new CommentServiceBuilder();
        var reply = new Comment { Id = 2, Body = "Reply", ParentCommentId = 1 };
        builder.Repository.Setup(r => r.AddAsync(5, UserId, "Reply", 1)).ReturnsAsync(reply);

        var result = await builder.Build().AddAsync(5, UserId, "Reply", 1);

        Assert.NotNull(result);
        Assert.Equal(1, result!.ParentCommentId);
        builder.Repository.Verify(r => r.AddAsync(5, UserId, "Reply", 1), Times.Once);
    }
}
