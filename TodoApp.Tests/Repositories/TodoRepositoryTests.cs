using Microsoft.EntityFrameworkCore;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Repositories;

public class TodoRepositoryTests
{
    private const string UserId = "user-1";
    private const string OtherUserId = "user-2";

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyCurrentUserItems()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_ReturnsOnlyCurrentUserItems))
            .WithItem(new TodoItem { Title = "Mine", UserId = UserId })
            .WithItem(new TodoItem { Title = "Other", UserId = OtherUserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.All)).ToList();

        Assert.Single(result);
        Assert.Equal("Mine", result[0].Title);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOrderedByCreatedAtDescending()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_ReturnsOrderedByCreatedAtDescending))
            .WithItem(new TodoItem { Title = "Old", CreatedAt = DateTime.UtcNow.AddDays(-2), UserId = UserId })
            .WithItem(new TodoItem { Title = "New", CreatedAt = DateTime.UtcNow, UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.All)).ToList();

        Assert.Equal("New", result[0].Title);
        Assert.Equal("Old", result[1].Title);
    }

    [Fact]
    public async Task GetAllAsync_ItemsWithDueDateSortBeforeItemsWithout()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_ItemsWithDueDateSortBeforeItemsWithout))
            .WithItem(new TodoItem { Title = "No date", UserId = UserId })
            .WithItem(new TodoItem { Title = "Has date", DueDate = DateTime.UtcNow.AddDays(3), UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.All)).ToList();

        Assert.Equal("Has date", result[0].Title);
        Assert.Equal("No date", result[1].Title);
    }

    [Fact]
    public async Task GetAllAsync_ItemsWithEarlierDueDateSortFirst()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_ItemsWithEarlierDueDateSortFirst))
            .WithItem(new TodoItem { Title = "Later", DueDate = DateTime.UtcNow.AddDays(10), UserId = UserId })
            .WithItem(new TodoItem { Title = "Sooner", DueDate = DateTime.UtcNow.AddDays(1), UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.All)).ToList();

        Assert.Equal("Sooner", result[0].Title);
        Assert.Equal("Later", result[1].Title);
    }

    [Fact]
    public async Task GetAllAsync_TodayFilter_ReturnsOnlyTodayItems()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_TodayFilter_ReturnsOnlyTodayItems))
            .WithItem(new TodoItem { Title = "Today", DueDate = DateTime.Today, UserId = UserId })
            .WithItem(new TodoItem { Title = "Tomorrow", DueDate = DateTime.Today.AddDays(1), UserId = UserId })
            .WithItem(new TodoItem { Title = "No date", UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.Today)).ToList();

        Assert.Single(result);
        Assert.Equal("Today", result[0].Title);
    }

    [Fact]
    public async Task GetAllAsync_WeekFilter_ReturnsOnlyItemsDueThisWeek()
    {
        var monday = DateTime.Today.AddDays(-(((int)DateTime.Today.DayOfWeek + 6) % 7));
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_WeekFilter_ReturnsOnlyItemsDueThisWeek))
            .WithItem(new TodoItem { Title = "This week", DueDate = monday.AddDays(2), UserId = UserId })
            .WithItem(new TodoItem { Title = "Next week", DueDate = monday.AddDays(8), UserId = UserId })
            .WithItem(new TodoItem { Title = "No date", UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.Week)).ToList();

        Assert.Single(result);
        Assert.Equal("This week", result[0].Title);
    }

    [Fact]
    public async Task GetAllAsync_MonthFilter_ReturnsOnlyItemsDueThisMonth()
    {
        var today = DateTime.Today;
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_MonthFilter_ReturnsOnlyItemsDueThisMonth))
            .WithItem(new TodoItem { Title = "This month", DueDate = new DateTime(today.Year, today.Month, 1), UserId = UserId })
            .WithItem(new TodoItem { Title = "Next month", DueDate = today.AddMonths(1), UserId = UserId })
            .WithItem(new TodoItem { Title = "No date", UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.Month)).ToList();

        Assert.Single(result);
        Assert.Equal("This month", result[0].Title);
    }

    [Fact]
    public async Task GetAllAsync_AllFilter_ReturnsAllItems()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_AllFilter_ReturnsAllItems))
            .WithItem(new TodoItem { Title = "Today", DueDate = DateTime.Today, UserId = UserId })
            .WithItem(new TodoItem { Title = "Next month", DueDate = DateTime.Today.AddMonths(2), UserId = UserId })
            .WithItem(new TodoItem { Title = "No date", UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.All)).ToList();

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_ShowCompletedFalse_ExcludesCompletedItems()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_ShowCompletedFalse_ExcludesCompletedItems))
            .WithItem(new TodoItem { Title = "Active", IsCompleted = false, UserId = UserId })
            .WithItem(new TodoItem { Title = "Done", IsCompleted = true, CompletedAt = DateTime.UtcNow, UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.All, showCompleted: false)).ToList();

        Assert.Single(result);
        Assert.Equal("Active", result[0].Title);
    }

    [Fact]
    public async Task GetAllAsync_ShowCompletedTrue_IncludesCompletedItems()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetAllAsync_ShowCompletedTrue_IncludesCompletedItems))
            .WithItem(new TodoItem { Title = "Active", IsCompleted = false, UserId = UserId })
            .WithItem(new TodoItem { Title = "Done", IsCompleted = true, CompletedAt = DateTime.UtcNow, UserId = UserId });
        var repo = builder.Build();

        var result = (await repo.GetAllAsync(UserId, TodoFilter.All, showCompleted: true)).ToList();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsItem()
    {
        var item = new TodoItem { Title = "Find me", UserId = UserId };
        await using var builder = new TodoRepositoryBuilder(nameof(GetByIdAsync_ExistingId_ReturnsItem))
            .WithItem(item);
        var repo = builder.Build();

        var result = await repo.GetByIdAsync(item.Id, UserId);

        Assert.NotNull(result);
        Assert.Equal("Find me", result!.Title);
    }

    [Fact]
    public async Task GetByIdAsync_OtherUsersItem_ReturnsNull()
    {
        var item = new TodoItem { Title = "Not mine", UserId = OtherUserId };
        await using var builder = new TodoRepositoryBuilder(nameof(GetByIdAsync_OtherUsersItem_ReturnsNull))
            .WithItem(item);
        var repo = builder.Build();

        var result = await repo.GetByIdAsync(item.Id, UserId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(GetByIdAsync_NonExistingId_ReturnsNull));
        var repo = builder.Build();

        var result = await repo.GetByIdAsync(999, UserId);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_PersistsAndReturnsItem()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(CreateAsync_PersistsAndReturnsItem));
        var repo = builder.Build();
        var item = new TodoItem { Title = "New", Priority = Priority.High, UserId = UserId };

        var result = await repo.CreateAsync(item, Array.Empty<int>());

        Assert.True(result.Id > 0);
        Assert.Equal(1, await builder.Context.TodoItems.CountAsync());
    }

    [Fact]
    public async Task UpdateAsync_ExistingItem_UpdatesFields()
    {
        var item = new TodoItem { Title = "Original", IsCompleted = false, UserId = UserId };
        await using var builder = new TodoRepositoryBuilder(nameof(UpdateAsync_ExistingItem_UpdatesFields))
            .WithItem(item);
        var repo = builder.Build();

        var updated = new TodoItem { Id = item.Id, Title = "Updated", IsCompleted = true, Priority = Priority.Low };
        var result = await repo.UpdateAsync(updated, UserId, Array.Empty<int>());

        Assert.NotNull(result);
        Assert.Equal("Updated", result!.Title);
        Assert.True(result.IsCompleted);
        Assert.NotNull(result.CompletedAt);
    }

    [Fact]
    public async Task UpdateAsync_PersistsDueDate()
    {
        var item = new TodoItem { Title = "Task", UserId = UserId };
        await using var builder = new TodoRepositoryBuilder(nameof(UpdateAsync_PersistsDueDate))
            .WithItem(item);
        var repo = builder.Build();
        var dueDate = new DateTime(2025, 11, 30);

        var updated = new TodoItem { Id = item.Id, Title = "Task", DueDate = dueDate };
        var result = await repo.UpdateAsync(updated, UserId, Array.Empty<int>());

        Assert.NotNull(result);
        Assert.Equal(dueDate, result!.DueDate);
    }

    [Fact]
    public async Task UpdateAsync_ClearsDueDateWhenSetToNull()
    {
        var item = new TodoItem { Title = "Task", DueDate = new DateTime(2025, 1, 1), UserId = UserId };
        await using var builder = new TodoRepositoryBuilder(nameof(UpdateAsync_ClearsDueDateWhenSetToNull))
            .WithItem(item);
        var repo = builder.Build();

        var updated = new TodoItem { Id = item.Id, Title = "Task", DueDate = null };
        var result = await repo.UpdateAsync(updated, UserId, Array.Empty<int>());

        Assert.NotNull(result);
        Assert.Null(result!.DueDate);
    }

    [Fact]
    public async Task UpdateAsync_OtherUsersItem_ReturnsNull()
    {
        var item = new TodoItem { Title = "Not mine", UserId = OtherUserId };
        await using var builder = new TodoRepositoryBuilder(nameof(UpdateAsync_OtherUsersItem_ReturnsNull))
            .WithItem(item);
        var repo = builder.Build();

        var updated = new TodoItem { Id = item.Id, Title = "Hacked" };
        var result = await repo.UpdateAsync(updated, UserId, Array.Empty<int>());

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_UncompleteItem_ClearsCompletedAt()
    {
        var item = new TodoItem { Title = "Done", IsCompleted = true, CompletedAt = DateTime.UtcNow, UserId = UserId };
        await using var builder = new TodoRepositoryBuilder(nameof(UpdateAsync_UncompleteItem_ClearsCompletedAt))
            .WithItem(item);
        var repo = builder.Build();

        var updated = new TodoItem { Id = item.Id, Title = "Done", IsCompleted = false };
        var result = await repo.UpdateAsync(updated, UserId, Array.Empty<int>());

        Assert.NotNull(result);
        Assert.False(result!.IsCompleted);
        Assert.Null(result.CompletedAt);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ReturnsNull()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(UpdateAsync_NonExistingId_ReturnsNull));
        var repo = builder.Build();

        var result = await repo.UpdateAsync(new TodoItem { Id = 999, Title = "Ghost" }, UserId, Array.Empty<int>());

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_RemovesAndReturnsTrue()
    {
        var item = new TodoItem { Title = "Delete me", UserId = UserId };
        await using var builder = new TodoRepositoryBuilder(nameof(DeleteAsync_ExistingId_RemovesAndReturnsTrue))
            .WithItem(item);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(item.Id, UserId);

        Assert.True(result);
        Assert.Equal(0, await builder.Context.TodoItems.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_OtherUsersItem_ReturnsFalse()
    {
        var item = new TodoItem { Title = "Not mine", UserId = OtherUserId };
        await using var builder = new TodoRepositoryBuilder(nameof(DeleteAsync_OtherUsersItem_ReturnsFalse))
            .WithItem(item);
        var repo = builder.Build();

        var result = await repo.DeleteAsync(item.Id, UserId);

        Assert.False(result);
        Assert.Equal(1, await builder.Context.TodoItems.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(DeleteAsync_NonExistingId_ReturnsFalse));
        var repo = builder.Build();

        var result = await repo.DeleteAsync(999, UserId);

        Assert.False(result);
    }

    [Fact]
    public async Task ExistsAsync_ExistingId_ReturnsTrue()
    {
        var item = new TodoItem { Title = "Exists", UserId = UserId };
        await using var builder = new TodoRepositoryBuilder(nameof(ExistsAsync_ExistingId_ReturnsTrue))
            .WithItem(item);
        var repo = builder.Build();

        Assert.True(await repo.ExistsAsync(item.Id));
    }

    [Fact]
    public async Task ExistsAsync_NonExistingId_ReturnsFalse()
    {
        await using var builder = new TodoRepositoryBuilder(nameof(ExistsAsync_NonExistingId_ReturnsFalse));
        var repo = builder.Build();

        Assert.False(await repo.ExistsAsync(999));
    }
}
