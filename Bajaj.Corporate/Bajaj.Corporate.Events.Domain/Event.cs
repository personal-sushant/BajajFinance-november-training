using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bajaj.Corporate.Events.Domain;

public class Event
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    [ForeignKey(nameof(OrganizationId))]
    public Organization? Organization { get; set; }

    public int CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public EventCategory? Category { get; set; }

    public int VenueId { get; set; }

    [ForeignKey(nameof(VenueId))]
    public Venue? Venue { get; set; }

    public int OrganizerId { get; set; }

    [ForeignKey(nameof(OrganizerId))]
    public Employee? Organizer { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200, ErrorMessage = "Title should not be more than 200 characters")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(255, ErrorMessage = "Banner url should not be more than 255 characters")]
    public string? BannerUrl { get; set; }

    [Required(ErrorMessage = "Start date time is required")]
    public DateTime StartDateTime { get; set; }

    [Required(ErrorMessage = "End date time is required")]
    public DateTime EndDateTime { get; set; }

    public DateTime? RegistrationDeadline { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Max attendees must be greater than 0")]
    public int? MaxAttendees { get; set; }

    [Required]
    public EventStatus Status { get; set; } = EventStatus.Draft;

    public bool IsMandatory { get; set; } = false;

    public ICollection<EventSession>? Sessions { get; set; }
    public ICollection<EventRegistration>? Registrations { get; set; }
    public ICollection<EventFeedback>? Feedbacks { get; set; }
}
