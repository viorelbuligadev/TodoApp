using Moq;
using TodoApp.Api.Repositories;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Builders;

internal sealed class CommentServiceBuilder
{
    public Mock<ICommentRepository> Repository { get; } = new();

    public CommentService Build()
    {
        return new CommentService(Repository.Object);
    }
}
