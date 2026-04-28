using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Tests.Builders;

internal sealed class TodoRepositoryBuilder : IAsyncDisposable
{
    public TodoDbContext Context { get; }

    public TodoRepositoryBuilder(string databaseName)
    {
        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        Context = new TodoDbContext(options);
    }

    public TodoRepositoryBuilder WithItem(TodoItem item)
    {
        Context.TodoItems.Add(item);
        Context.SaveChanges();
        return this;
    }

    public TodoRepositoryBuilder WithTag(Tag tag)
    {
        Context.Tags.Add(tag);
        Context.SaveChanges();
        return this;
    }

    public TodoRepository Build()
    {
        return new TodoRepository(Context);
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
    }
}
