using Moq;
using TodoApp.Api.Repositories;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Builders;

internal sealed class TagServiceBuilder
{
    public Mock<ITagRepository> Repository { get; } = new();

    public TagService Build()
    {
        return new TagService(Repository.Object);
    }
}
