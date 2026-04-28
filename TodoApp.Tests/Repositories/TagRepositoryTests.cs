using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Repositories;

public class TagRepositoryTests
{
    private const string UserId = "user-1";
    private const string OtherUserId = "user-2";

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyCurrentUserTags()
    {
        await using var builder = new TagRepositoryBuilder(nameof(GetAllAsync_ReturnsOnlyCurrentUserTags))
            .WithTag(new Tag { Name = "Mine", UserId = UserId })
            .WithTag(new Tag { Name = "Other", UserId = OtherUserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId)).ToList();

        Assert.Single(result);
        Assert.Equal("Mine", result[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsTagsOrderedByName()
    {
        await using var builder = new TagRepositoryBuilder(nameof(GetAllAsync_ReturnsTagsOrderedByName))
            .WithTag(new Tag { Name = "Work", UserId = UserId })
            .WithTag(new Tag { Name = "Personal", UserId = UserId })
            .WithTag(new Tag { Name = "Shopping", UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId)).ToList();

        Assert.Equal("Personal", result[0].Name);
        Assert.Equal("Shopping", result[1].Name);
        Assert.Equal("Work", result[2].Name);
    }

    [Fact]
    public async Task CreateAsync_PersistsAndReturnsTag()
    {
        await using var builder = new TagRepositoryBuilder(nameof(CreateAsync_PersistsAndReturnsTag));
        var repo = builder.Build();
        var tag = new Tag { Name = "Work", UserId = UserId };

        var result = await repo.CreateAsync(tag);

        Assert.True(result.Id > 0);
        Assert.Equal(1, builder.Context.Tags.Count());
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_RemovesAndReturnsTrue()
    {
        var tag = new Tag { Name = "Work", UserId = UserId };
        await using var builder = new TagRepositoryBuilder(nameof(DeleteAsync_ExistingId_RemovesAndReturnsTrue))
            .WithTag(tag);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(tag.Id, UserId);

        Assert.True(result);
        Assert.Equal(0, builder.Context.Tags.Count());
    }

    [Fact]
    public async Task DeleteAsync_OtherUsersTag_ReturnsFalse()
    {
        var tag = new Tag { Name = "Work", UserId = OtherUserId };
        await using var builder = new TagRepositoryBuilder(nameof(DeleteAsync_OtherUsersTag_ReturnsFalse))
            .WithTag(tag);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(tag.Id, UserId);

        Assert.False(result);
        Assert.Equal(1, builder.Context.Tags.Count());
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        await using var builder = new TagRepositoryBuilder(nameof(DeleteAsync_NonExistingId_ReturnsFalse));
        var repo = builder.Build();

        var result = await repo.DeleteAsync(999, UserId);

        Assert.False(result);
    }
}
