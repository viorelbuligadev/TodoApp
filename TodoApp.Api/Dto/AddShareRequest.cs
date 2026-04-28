using System.ComponentModel.DataAnnotations;
using TodoApp.Api.Models;

namespace TodoApp.Api.Dto;

public class AddShareRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public AccessLevel AccessLevel { get; set; } = AccessLevel.ReadOnly;
}
