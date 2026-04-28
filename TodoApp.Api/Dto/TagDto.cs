using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class TagDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public static TagDto From(Tag tag)
    {
        return new TagDto
        {
            Id = tag.Id,
            Name = tag.Name
        };
    }
}
