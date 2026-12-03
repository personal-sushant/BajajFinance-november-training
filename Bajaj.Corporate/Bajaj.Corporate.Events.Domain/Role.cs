using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Role
{
    [Key]
    public int RoleId { get; set; }
    [Required(ErrorMessage ="role name is required")]
    [MaxLength(50,ErrorMessage ="Role name should not be more than 50")]

    public string RoleName { get; set; } = string.Empty;

    [Required(ErrorMessage = "role description is required")]
    [MaxLength(150, ErrorMessage = "role description should not be more than 150")]
    public string Description { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}
