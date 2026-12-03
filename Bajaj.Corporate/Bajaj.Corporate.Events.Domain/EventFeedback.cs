using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Domain;

[Index(nameof(EventId), nameof(EmployeeId), IsUnique = true)]  // one feedback per employee per event
public class EventFeedback
{
    [Key]
    public int Id { get; set; }

    public int EventId { get; set; }

    [ForeignKey(nameof(EventId))]
    public Event? Event { get; set; }

    public int EmployeeId { get; set; }

    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }

    [Required(ErrorMessage = "Rating is required")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int Rating { get; set; }

    public string? Comments { get; set; }

    [Required]
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
