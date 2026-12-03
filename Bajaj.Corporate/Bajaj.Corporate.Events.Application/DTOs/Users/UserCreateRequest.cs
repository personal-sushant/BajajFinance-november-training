using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Application.DTOs.Users;

public sealed class UserCreateRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }
}
