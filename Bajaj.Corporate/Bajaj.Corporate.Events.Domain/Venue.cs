using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bajaj.Corporate.Events.Domain;

public class Venue
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    [ForeignKey(nameof(OrganizationId))]
    public Organization? Organization { get; set; }

    [Required(ErrorMessage = "Venue name is required")]
    [MaxLength(150, ErrorMessage = "Venue name should not be more than 150 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location type is required")]
    public LocationType LocationType { get; set; }

    [Required(ErrorMessage = "Address or link is required")]
    [MaxLength(255, ErrorMessage = "Address or link should not be more than 255 characters")]
    public string AddressOrLink { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Max capacity must be greater than 0")]
    public int? MaxCapacity { get; set; }

    public ICollection<Event>? Events { get; set; }
}
