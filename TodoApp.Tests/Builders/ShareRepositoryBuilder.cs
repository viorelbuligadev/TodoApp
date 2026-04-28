using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Tests.Builders;

internal sealed class ShareRepositoryBuilder : IAsyncDisposable
{
    public TodoDbContext Context { get; }
    public Mock<UserManager<ApplicationUser>> UserManager { get; }

    public ShareRepositoryBuilder(string databaseName)
    {
        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        Context = new TodoDbContext(options);

        var store = new Mock<IUserStore<ApplicationUser>>();
        UserManager = new Mock<UserManager<ApplicationUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    public ShareRepositoryBuilder WithTodoItem(TodoItem item)
    {
        Context.TodoItems.Add(item);
        Context.SaveChanges();
        return this;
    }

    public ShareRepositoryBuilder WithShare(TodoItemShare share)
    {
        Context.TodoItemShares.Add(share);
        Context.SaveChanges();
        return this;
    }

    public ShareRepository Build()
    {
        return new ShareRepository(Context, UserManager.Object);
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
    }
}
