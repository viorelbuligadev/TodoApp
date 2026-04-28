using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Services;

public class TagServiceTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task GetAllAsync_ReturnsUserTags()
    {
        var builder = new TagServiceBuilder();
        var tags = new List<Tag>
        {
            new() { Id = 1, Name = "Work", UserId = UserId },
            new() { Id = 2, Name = "Personal", UserId = UserId }
        };
        builder.Repository.Setup(r => r.GetAllAsync(UserId)).ReturnsAsync(tags);

        var result = await builder.Build().GetAllAsync(UserId);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task CreateAsync_BuildsTagAndCallsRepository()
    {
        var builder = new TagServiceBuilder();
        var request = new CreateTagRequest { Name = "Shopping" };
        builder.Repository
            .Setup(r => r.CreateAsync(It.IsAny<Tag>()))
            .ReturnsAsync(new Tag { Id = 1, Name = "Shopping", UserId = UserId });

        var result = await builder.Build().CreateAsync(request, UserId);

        Assert.Equal("Shopping", result.Name);
        builder.Repository.Verify(r => r.CreateAsync(It.Is<Tag>(t =>
            t.Name == "Shopping" && t.UserId == UserId)), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_ReturnsTrue()
    {
        var builder = new TagServiceBuilder();
        builder.Repository.Setup(r => r.DeleteAsync(1, UserId)).ReturnsAsync(true);

        var result = await builder.Build().DeleteAsync(1, UserId);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        var builder = new TagServiceBuilder();
        builder.Repository.Setup(r => r.DeleteAsync(99, UserId)).ReturnsAsync(false);

        var result = await builder.Build().DeleteAsync(99, UserId);

        Assert.False(result);
    }
}
