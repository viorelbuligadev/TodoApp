using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Tests.Builders;

internal sealed class TagRepositoryBuilder : IAsyncDisposable
{
    public TodoDbContext Context { get; }

    public TagRepositoryBuilder(string databaseName)
    {
        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        Context = new TodoDbContext(options);
    }

    public TagRepositoryBuilder WithTag(Tag tag)
    {
        Context.Tags.Add(tag);
        Context.SaveChanges();
        return this;
    }

    public TagRepository Build()
    {
        return new TagRepository(Context);
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
    }
}
