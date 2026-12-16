using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs.Requests;

public class RegisterRequest
{
    [Required, StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    // BCrypt only uses the first 72 bytes, so we cap the length at 72
    [Required, StringLength(72, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}