using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Application.DTOs.Users;

public sealed class UserUpdateRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Password { get; set; }

    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }
}
