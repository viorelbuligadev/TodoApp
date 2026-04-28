using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Tests.Builders;

internal sealed class SubtaskRepositoryBuilder : IAsyncDisposable
{
    public TodoDbContext Context { get; }

    public SubtaskRepositoryBuilder(string databaseName)
    {
        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        Context = new TodoDbContext(options);
    }

    public SubtaskRepositoryBuilder WithTodoItem(TodoItem item)
    {
        Context.TodoItems.Add(item);
        Context.SaveChanges();
        return this;
    }

    public SubtaskRepositoryBuilder WithSubtask(Subtask subtask)
    {
        Context.Subtasks.Add(subtask);
        Context.SaveChanges();
        return this;
    }

    public SubtaskRepositoryBuilder WithShare(TodoItemShare share)
    {
        Context.TodoItemShares.Add(share);
        Context.SaveChanges();
        return this;
    }

    public SubtaskRepository Build()
    {
        return new SubtaskRepository(Context);
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
    }
}
