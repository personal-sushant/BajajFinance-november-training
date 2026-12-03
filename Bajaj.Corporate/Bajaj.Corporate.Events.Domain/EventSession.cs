using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bajaj.Corporate.Events.Domain;

public class EventSession
{
    [Key]
    public int Id { get; set; }

    public int EventId { get; set; }

    [ForeignKey(nameof(EventId))]
    public Event? Event { get; set; }

    [Required(ErrorMessage = "Session title is required")]
    [MaxLength(200, ErrorMessage = "Session title should not be more than 200 characters")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(150, ErrorMessage = "Speaker name should not be more than 150 characters")]
    public string? SpeakerName { get; set; }

    [Required(ErrorMessage = "Start time is required")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "End time is required")]
    public DateTime EndTime { get; set; }

    [MaxLength(100, ErrorMessage = "Room or track should not be more than 100 characters")]
    public string? RoomOrTrack { get; set; }
}
