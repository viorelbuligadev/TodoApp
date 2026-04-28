using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Dto;

public class CreateSubtaskApiRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
}
