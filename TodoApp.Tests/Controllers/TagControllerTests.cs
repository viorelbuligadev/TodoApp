using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Web.Controllers;
using TodoApp.Web.Models;

namespace TodoApp.Tests.Controllers;

public class TagControllerTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task Index_ReturnsViewWithUserTags()
    {
        var builder = new TagControllerBuilder();
        var tags = new List<Tag>
        {
            new() { Id = 1, Name = "Work", UserId = UserId },
            new() { Id = 2, Name = "Personal", UserId = UserId }
        };
        builder.TagApiClient.Setup(a => a.GetAllTagsAsync()).ReturnsAsync(tags);

        var result = await builder.Build().Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Tag>>(view.Model);
        Assert.Equal(2, model.Count());
    }

    [Fact]
    public async Task Create_ValidName_RedirectsToIndex()
    {
        var builder = new TagControllerBuilder();
        builder.TagApiClient.Setup(a => a.CreateTagAsync("Work")).ReturnsAsync(true);

        var result = await builder.Build().Create("Work");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TagController.Index), redirect.ActionName);
    }

    [Fact]
    public async Task Create_ValidName_TrimsAndPassesToApiClient()
    {
        var builder = new TagControllerBuilder();
        builder.TagApiClient.Setup(a => a.CreateTagAsync("Work")).ReturnsAsync(true);

        await builder.Build().Create("  Work  ");

        builder.TagApiClient.Verify(a => a.CreateTagAsync("Work"), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_EmptyName_RedirectsWithoutCallingApiClient(string? name)
    {
        var builder = new TagControllerBuilder();

        var result = await builder.Build().Create(name!);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TagController.Index), redirect.ActionName);
        builder.TagApiClient.Verify(a => a.CreateTagAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Delete_CallsApiClientAndRedirects()
    {
        var builder = new TagControllerBuilder();
        builder.TagApiClient.Setup(a => a.DeleteTagAsync(1)).ReturnsAsync(true);

        var result = await builder.Build().Delete(1);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TagController.Index), redirect.ActionName);
        builder.TagApiClient.Verify(a => a.DeleteTagAsync(1), Times.Once);
    }
}
