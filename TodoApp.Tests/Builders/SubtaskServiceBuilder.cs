using Moq;
using TodoApp.Api.Repositories;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Builders;

internal sealed class SubtaskServiceBuilder
{
    public Mock<ISubtaskRepository> Repository { get; } = new();

    public SubtaskService Build()
    {
        return new SubtaskService(Repository.Object);
    }
}
