using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using TodoApp.Api.Repositories;

namespace TodoApp.Tests.Builders;

internal sealed class CommentRepositoryBuilder : IAsyncDisposable
{
    public TodoDbContext Context { get; }
    private readonly SqliteConnection _connection;

    public CommentRepositoryBuilder(string databaseName)
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        using var pragma = _connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = OFF";
        pragma.ExecuteNonQuery();

        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new TodoDbContext(options);
        Context.Database.EnsureCreated();
    }

    public CommentRepositoryBuilder WithTodoItem(TodoItem item)
    {
        Context.TodoItems.Add(item);
        Context.SaveChanges();
        return this;
    }

    public CommentRepositoryBuilder WithShare(TodoItemShare share)
    {
        Context.TodoItemShares.Add(share);
        Context.SaveChanges();
        return this;
    }

    public CommentRepositoryBuilder WithComment(Comment comment)
    {
        Context.Comments.Add(comment);
        Context.SaveChanges();
        return this;
    }

    public CommentRepository Build()
    {
        return new CommentRepository(Context);
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
