using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Dto;

public class ForgotPasswordRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string CallbackUrl { get; set; } = string.Empty;
}
