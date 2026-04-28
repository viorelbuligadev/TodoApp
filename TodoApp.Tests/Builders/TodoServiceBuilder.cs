using Moq;
using TodoApp.Api.Repositories;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Builders;

internal sealed class TodoServiceBuilder
{
    public Mock<ITodoRepository> Repository { get; } = new();

    public TodoService Build()
    {
        return new TodoService(Repository.Object);
    }
}
