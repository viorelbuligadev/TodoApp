using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Repositories;

public class ShareRepositoryTests
{
    private const string OwnerId = "owner-1";
    private const string SharedUserId = "shared-1";
    private const string SharedUserEmail = "shared@example.com";

    [Fact]
    public async Task ShareAsync_NotOwner_ReturnsNotOwner()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(ShareAsync_NotOwner_ReturnsNotOwner))
            .WithTodoItem(item);
        var repo = builder.Build();

        var result = await repo.ShareAsync(item.Id, "other-user", SharedUserEmail, AccessLevel.ReadOnly);

        Assert.Equal(ShareResult.NotOwner, result);
    }

    [Fact]
    public async Task ShareAsync_UserNotFound_ReturnsUserNotFound()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(ShareAsync_UserNotFound_ReturnsUserNotFound))
            .WithTodoItem(item);
        builder.UserManager.Setup(m => m.FindByEmailAsync(SharedUserEmail)).ReturnsAsync((ApplicationUser?)null);
        var repo = builder.Build();

        var result = await repo.ShareAsync(item.Id, OwnerId, SharedUserEmail, AccessLevel.ReadOnly);

        Assert.Equal(ShareResult.UserNotFound, result);
    }

    [Fact]
    public async Task ShareAsync_AlreadyShared_ReturnsAlreadyShared()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(ShareAsync_AlreadyShared_ReturnsAlreadyShared))
            .WithTodoItem(item);
        builder.WithShare(new TodoItemShare { TodoItemId = item.Id, SharedWithUserId = SharedUserId, AccessLevel = AccessLevel.ReadOnly });
        var sharedUser = new ApplicationUser { Id = SharedUserId, Email = SharedUserEmail };
        builder.UserManager.Setup(m => m.FindByEmailAsync(SharedUserEmail)).ReturnsAsync(sharedUser);
        var repo = builder.Build();

        var result = await repo.ShareAsync(item.Id, OwnerId, SharedUserEmail, AccessLevel.ReadOnly);

        Assert.Equal(ShareResult.AlreadyShared, result);
    }

    [Fact]
    public async Task ShareAsync_ValidRequest_PersistsShare()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(ShareAsync_ValidRequest_PersistsShare))
            .WithTodoItem(item);
        var sharedUser = new ApplicationUser { Id = SharedUserId, Email = SharedUserEmail };
        builder.UserManager.Setup(m => m.FindByEmailAsync(SharedUserEmail)).ReturnsAsync(sharedUser);
        var repo = builder.Build();

        var result = await repo.ShareAsync(item.Id, OwnerId, SharedUserEmail, AccessLevel.Edit);

        Assert.Equal(ShareResult.Success, result);
        Assert.Equal(1, builder.Context.TodoItemShares.Count());
        var saved = builder.Context.TodoItemShares.First();
        Assert.Equal(SharedUserId, saved.SharedWithUserId);
        Assert.Equal(AccessLevel.Edit, saved.AccessLevel);
    }

    [Fact]
    public async Task UnshareAsync_NotOwner_ReturnsFalse()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        var share = new TodoItemShare { TodoItemId = item.Id, SharedWithUserId = SharedUserId, AccessLevel = AccessLevel.ReadOnly };
        await using var builder = new ShareRepositoryBuilder(nameof(UnshareAsync_NotOwner_ReturnsFalse))
            .WithTodoItem(item)
            .WithShare(share);
        var repo = builder.Build();

        var result = await repo.UnshareAsync(item.Id, "other-user", SharedUserId);

        Assert.False(result);
        Assert.Equal(1, builder.Context.TodoItemShares.Count());
    }

    [Fact]
    public async Task UnshareAsync_ValidRequest_RemovesShare()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(UnshareAsync_ValidRequest_RemovesShare))
            .WithTodoItem(item);
        builder.WithShare(new TodoItemShare { TodoItemId = item.Id, SharedWithUserId = SharedUserId, AccessLevel = AccessLevel.ReadOnly });
        var repo = builder.Build();

        var result = await repo.UnshareAsync(item.Id, OwnerId, SharedUserId);

        Assert.True(result);
        Assert.Equal(0, builder.Context.TodoItemShares.Count());
    }

    [Fact]
    public async Task GetSharesForItemAsync_NotOwner_ReturnsEmpty()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(GetSharesForItemAsync_NotOwner_ReturnsEmpty))
            .WithTodoItem(item);
        var repo = builder.Build();

        var result = await repo.GetSharesForItemAsync(item.Id, "other-user");

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetSharesForItemAsync_Owner_ReturnsShares()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        var sharedUser = new ApplicationUser { Id = SharedUserId, Email = SharedUserEmail };
        await using var builder = new ShareRepositoryBuilder(nameof(GetSharesForItemAsync_Owner_ReturnsShares))
            .WithTodoItem(item);
        builder.Context.Users.Add(sharedUser);
        builder.Context.SaveChanges();
        builder.Context.TodoItemShares.Add(new TodoItemShare { TodoItemId = item.Id, SharedWithUserId = SharedUserId, AccessLevel = AccessLevel.Edit });
        builder.Context.SaveChanges();
        var repo = builder.Build();

        var result = await repo.GetSharesForItemAsync(item.Id, OwnerId);

        Assert.Single(result);
        Assert.Equal(SharedUserId, result[0].SharedWithUserId);
    }

    [Fact]
    public async Task GetShareAsync_NotShared_ReturnsNull()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(GetShareAsync_NotShared_ReturnsNull))
            .WithTodoItem(item);
        var repo = builder.Build();

        var result = await repo.GetShareAsync(item.Id, SharedUserId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetShareAsync_Shared_ReturnsShareWithTodoItem()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(GetShareAsync_Shared_ReturnsShareWithTodoItem))
            .WithTodoItem(item);
        builder.Context.TodoItemShares.Add(new TodoItemShare { TodoItemId = item.Id, SharedWithUserId = SharedUserId, AccessLevel = AccessLevel.ReadOnly });
        builder.Context.SaveChanges();
        var repo = builder.Build();

        var result = await repo.GetShareAsync(item.Id, SharedUserId);

        Assert.NotNull(result);
        Assert.Equal(item.Id, result!.TodoItem.Id);
        Assert.Equal(AccessLevel.ReadOnly, result.AccessLevel);
    }

    [Fact]
    public async Task ToggleCompleteAsync_NoEditAccess_ReturnsFalse()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId };
        await using var builder = new ShareRepositoryBuilder(nameof(ToggleCompleteAsync_NoEditAccess_ReturnsFalse))
            .WithTodoItem(item);
        builder.Context.TodoItemShares.Add(new TodoItemShare { TodoItemId = item.Id, SharedWithUserId = SharedUserId, AccessLevel = AccessLevel.ReadOnly });
        builder.Context.SaveChanges();
        var repo = builder.Build();

        var result = await repo.ToggleCompleteAsync(item.Id, SharedUserId);

        Assert.False(result);
    }

    [Fact]
    public async Task ToggleCompleteAsync_HasEditAccess_TogglesAndReturnsTrue()
    {
        var item = new TodoItem { Title = "T", UserId = OwnerId, IsCompleted = false };
        await using var builder = new ShareRepositoryBuilder(nameof(ToggleCompleteAsync_HasEditAccess_TogglesAndReturnsTrue))
            .WithTodoItem(item);
        builder.Context.TodoItemShares.Add(new TodoItemShare { TodoItemId = item.Id, SharedWithUserId = SharedUserId, AccessLevel = AccessLevel.Edit });
        builder.Context.SaveChanges();
        var repo = builder.Build();

        var result = await repo.ToggleCompleteAsync(item.Id, SharedUserId);

        Assert.True(result);
        Assert.True(builder.Context.TodoItems.First().IsCompleted);
    }
}
