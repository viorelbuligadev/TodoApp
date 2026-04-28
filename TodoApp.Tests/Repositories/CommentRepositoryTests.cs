using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Repositories;

public class CommentRepositoryTests
{
    private const string OwnerId = "owner-1";
    private const string SharedUserId = "shared-1";
    private const string StrangerId = "stranger-1";

    [Fact]
    public async Task AddAsync_Owner_PersistsComment()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new CommentRepositoryBuilder(nameof(AddAsync_Owner_PersistsComment))
            .WithTodoItem(item);
        var repo = builder.Build();

        var result = await repo.AddAsync(item.Id, OwnerId, "Hello");

        Assert.NotNull(result);
        Assert.Equal("Hello", result!.Body);
        Assert.Equal(OwnerId, result.AuthorId);
        Assert.Equal(1, builder.Context.Comments.Count());
    }

    [Fact]
    public async Task AddAsync_SharedUser_PersistsComment()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new CommentRepositoryBuilder(nameof(AddAsync_SharedUser_PersistsComment))
            .WithTodoItem(item);
        builder.WithShare(new TodoItemShare { TodoItemId = item.Id, SharedWithUserId = SharedUserId, AccessLevel = AccessLevel.ReadOnly });
        var repo = builder.Build();

        var result = await repo.AddAsync(item.Id, SharedUserId, "From shared user");

        Assert.NotNull(result);
        Assert.Equal(1, builder.Context.Comments.Count());
    }

    [Fact]
    public async Task AddAsync_NoAccess_ReturnsNull()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new CommentRepositoryBuilder(nameof(AddAsync_NoAccess_ReturnsNull))
            .WithTodoItem(item);
        var repo = builder.Build();

        var result = await repo.AddAsync(item.Id, StrangerId, "Unauthorized");

        Assert.Null(result);
        Assert.Equal(0, builder.Context.Comments.Count());
    }

    [Fact]
    public async Task DeleteAsync_Author_DeletesCommentAndReturnsTrue()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new CommentRepositoryBuilder(nameof(DeleteAsync_Author_DeletesCommentAndReturnsTrue))
            .WithTodoItem(item);
        var comment = new Comment { TodoItemId = item.Id, AuthorId = SharedUserId, Body = "Hi" };
        builder.WithComment(comment);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(comment.Id, SharedUserId);

        Assert.True(result);
        Assert.Equal(0, builder.Context.Comments.Count());
    }

    [Fact]
    public async Task DeleteAsync_TodoOwner_CanDeleteOthersComment()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new CommentRepositoryBuilder(nameof(DeleteAsync_TodoOwner_CanDeleteOthersComment))
            .WithTodoItem(item);
        var comment = new Comment { TodoItemId = item.Id, AuthorId = SharedUserId, Body = "Hi" };
        builder.WithComment(comment);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(comment.Id, OwnerId);

        Assert.True(result);
        Assert.Equal(0, builder.Context.Comments.Count());
    }

    [Fact]
    public async Task DeleteAsync_NotAuthorOrOwner_ReturnsFalse()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new CommentRepositoryBuilder(nameof(DeleteAsync_NotAuthorOrOwner_ReturnsFalse))
            .WithTodoItem(item);
        var comment = new Comment { TodoItemId = item.Id, AuthorId = SharedUserId, Body = "Hi" };
        builder.WithComment(comment);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(comment.Id, StrangerId);

        Assert.False(result);
        Assert.Equal(1, builder.Context.Comments.Count());
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        await using var builder = new CommentRepositoryBuilder(nameof(DeleteAsync_NonExistingId_ReturnsFalse));
        var repo = builder.Build();

        var result = await repo.DeleteAsync(999, OwnerId);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_WithDescendants_DeletesEntireSubtree()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new CommentRepositoryBuilder(nameof(DeleteAsync_WithDescendants_DeletesEntireSubtree))
            .WithTodoItem(item);
        var parent = new Comment { TodoItemId = item.Id, AuthorId = OwnerId, Body = "Parent" };
        builder.WithComment(parent);
        var child = new Comment { TodoItemId = item.Id, AuthorId = OwnerId, Body = "Child", ParentCommentId = parent.Id };
        builder.WithComment(child);
        var grandchild = new Comment { TodoItemId = item.Id, AuthorId = OwnerId, Body = "Grandchild", ParentCommentId = child.Id };
        builder.WithComment(grandchild);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(parent.Id, OwnerId);

        Assert.True(result);
        Assert.Equal(0, builder.Context.Comments.Count());
    }

    [Fact]
    public async Task AddAsync_Reply_SetsParentCommentId()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new CommentRepositoryBuilder(nameof(AddAsync_Reply_SetsParentCommentId))
            .WithTodoItem(item);
        var parent = new Comment { TodoItemId = item.Id, AuthorId = OwnerId, Body = "Parent" };
        builder.WithComment(parent);
        var repo = builder.Build();

        var result = await repo.AddAsync(item.Id, OwnerId, "Reply text", parent.Id);

        Assert.NotNull(result);
        Assert.Equal(parent.Id, result!.ParentCommentId);
        Assert.Equal(2, builder.Context.Comments.Count());
    }
}
