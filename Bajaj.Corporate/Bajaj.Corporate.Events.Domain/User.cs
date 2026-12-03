using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class User
{
    [Key]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [MaxLength(100, ErrorMessage = "Email should not be more than 100 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "password is required")]
    [MaxLength(100, ErrorMessage = "password should not be more than 100")]
    public string Password { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public Role? Role { get; set; }
}
