using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bajaj.Corporate.Events.Domain;

public class EventCategory
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    [ForeignKey(nameof(OrganizationId))]
    public Organization? Organization { get; set; }

    [Required(ErrorMessage = "Category name is required")]
    [MaxLength(100, ErrorMessage = "Category name should not be more than 100 characters")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(7, ErrorMessage = "Color code should be a hex value like #FF5733")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color code should be a hex value like #FF5733")]
    public string? ColorCode { get; set; }

    [MaxLength(50, ErrorMessage = "Icon should not be more than 50 characters")]
    public string? Icon { get; set; }

    public ICollection<Event>? Events { get; set; }
}
