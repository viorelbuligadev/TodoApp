using System.Net;
using TodoApp.Web.Models;

namespace TodoApp.Web.Services;

public class TodoApiClient : AuthenticatedApiClient, ITodoApiClient
{
    public TodoApiClient(HttpClient httpClient, IHttpContextAccessor contextAccessor)
        : base(httpClient, contextAccessor)
    {
    }

    public async Task<IEnumerable<TodoItem>> GetAllTodosAsync(TodoFilter filter, bool showCompleted, int? tagId)
    {
        var url = $"/api/todos?filter={filter}&showCompleted={showCompleted}";
        if (tagId.HasValue)
        {
            url += $"&tagId={tagId.Value}";
        }

        var response = await SendAuthenticatedAsync(HttpMethod.Get, url);

        if (!response.IsSuccessStatusCode)
        {
            return Enumerable.Empty<TodoItem>();
        }

        var dtos = await response.Content.ReadFromJsonAsync<List<TodoDto>>(JsonOptions) ?? new List<TodoDto>();
        return dtos.Select(MapTodoItem);
    }

    public async Task<IReadOnlyList<TodoItemShare>> GetSharedTodosAsync()
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Get, "/api/todos/shared");

        if (!response.IsSuccessStatusCode)
        {
            return Array.Empty<TodoItemShare>();
        }

        var dtos = await response.Content.ReadFromJsonAsync<List<SharedTodoDto>>(JsonOptions) ?? new List<SharedTodoDto>();
        return dtos.Select(dto => new TodoItemShare
        {
            TodoItem = MapTodoItem(dto),
            AccessLevel = Enum.TryParse<AccessLevel>(dto.AccessLevel, out var level) ? level : AccessLevel.ReadOnly
        }).ToList();
    }

    public async Task<TodoDetailResult?> GetTodoDetailAsync(int id)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Get, $"/api/todos/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound || !response.IsSuccessStatusCode)
        {
            return null;
        }

        var dto = await response.Content.ReadFromJsonAsync<TodoDetailDto>(JsonOptions);

        if (dto is null)
        {
            return null;
        }

        var item = MapTodoItemDetail(dto);

        return new TodoDetailResult
        {
            TodoItem = item,
            IsOwner = dto.IsOwner,
            AccessLevel = dto.AccessLevel is not null && Enum.TryParse<AccessLevel>(dto.AccessLevel, out var lvl) ? lvl : null,
            Shares = (dto.Shares ?? new List<ShareDto>()).Select(s => new TodoItemShare
            {
                SharedWithUserId = s.UserId,
                SharedWithUser = new ApplicationUser { Id = s.UserId, Email = s.Email },
                AccessLevel = Enum.TryParse<AccessLevel>(s.AccessLevel, out var al) ? al : AccessLevel.ReadOnly
            }).ToList()
        };
    }

    public async Task<TodoItem?> CreateTodoAsync(string title, string? description, Priority priority, DateTime? dueDate, List<int> tagIds)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Post, "/api/todos",
            new { Title = title, Description = description, Priority = priority.ToString(), DueDate = dueDate, TagIds = tagIds });

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var dto = await response.Content.ReadFromJsonAsync<TodoDto>(JsonOptions);
        return dto is null ? null : MapTodoItem(dto);
    }

    public async Task<bool> UpdateTodoAsync(int id, string title, string? description, Priority priority, bool isCompleted, DateTime? dueDate, List<int> tagIds)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Put, $"/api/todos/{id}",
            new { Title = title, Description = description, Priority = priority.ToString(), IsCompleted = isCompleted, DueDate = dueDate, TagIds = tagIds });

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTodoAsync(int id)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Delete, $"/api/todos/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ToggleTodoAsync(int id)
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Post, $"/api/todos/{id}/toggle");
        return response.IsSuccessStatusCode;
    }

    private static TodoItem MapTodoItem(TodoDto dto)
    {
        return new TodoItem
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted,
            Priority = Enum.TryParse<Priority>(dto.Priority, out var p) ? p : Priority.Medium,
            DueDate = dto.DueDate,
            CreatedAt = dto.CreatedAt,
            CompletedAt = dto.CompletedAt,
            Tags = dto.Tags.Select(t => new Tag { Id = t.Id, Name = t.Name }).ToList(),
            Subtasks = dto.Subtasks.Select(s => new Subtask { Id = s.Id, Title = s.Title, IsCompleted = s.IsCompleted, Order = s.Order }).ToList()
        };
    }

    private static TodoItem MapTodoItemDetail(TodoDetailDto dto)
    {
        var item = MapTodoItem(dto);
        item.Comments = FlattenComments(dto.Comments);
        return item;
    }

    private static List<Comment> FlattenComments(List<CommentDto> dtos)
    {
        var result = new List<Comment>();

        foreach (var dto in dtos)
        {
            result.Add(MapComment(dto));
            result.AddRange(FlattenComments(dto.Replies));
        }

        return result;
    }

    private static Comment MapComment(CommentDto dto)
    {
        return new Comment
        {
            Id = dto.Id,
            Body = dto.Body,
            Author = new ApplicationUser { Id = dto.Author.Id, Email = dto.Author.Email },
            CreatedAt = dto.CreatedAt,
            ParentCommentId = dto.ParentCommentId,
            Replies = dto.Replies.Select(MapComment).ToList<Comment>()
        };
    }

    private class TodoDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public string Priority { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public List<TagDto> Tags { get; set; } = new();
        public List<SubtaskDto> Subtasks { get; set; } = new();
    }

    private sealed class TodoDetailDto : TodoDto
    {
        public List<CommentDto> Comments { get; set; } = new();
        public List<ShareDto> Shares { get; set; } = new();
        public bool IsOwner { get; set; }
        public string? AccessLevel { get; set; }
    }

    private sealed class SharedTodoDto : TodoDto
    {
        public string AccessLevel { get; set; } = string.Empty;
    }

    private sealed class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    private sealed class SubtaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public int Order { get; set; }
    }

    private sealed class CommentDto
    {
        public int Id { get; set; }
        public string Body { get; set; } = string.Empty;
        public CommentAuthorDto Author { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public int? ParentCommentId { get; set; }
        public List<CommentDto> Replies { get; set; } = new();
    }

    private sealed class CommentAuthorDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    private sealed class ShareDto
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AccessLevel { get; set; } = string.Empty;
    }
}
