using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Domain;

[Index(nameof(Domain), IsUnique = true)]
public class Organization
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Organization name is required")]
    [MaxLength(150, ErrorMessage = "Organization name should not be more than 150 characters")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "Domain should not be more than 100 characters")]
    public string? Domain { get; set; }

    [MaxLength(255, ErrorMessage = "Logo url should not be more than 255 characters")]
    public string? LogoUrl { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Department>? Departments { get; set; }
    public ICollection<Employee>? Employees { get; set; }
    public ICollection<EventCategory>? EventCategories { get; set; }
    public ICollection<Venue>? Venues { get; set; }
    public ICollection<Event>? Events { get; set; }
}
