using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Domain;

[Index(nameof(EventId), nameof(EmployeeId), IsUnique = true)]  // one registration per employee per event
[Index(nameof(QrCodeToken), IsUnique = true)]
public class EventRegistration
{
    [Key]
    public int Id { get; set; }

    public int EventId { get; set; }

    [ForeignKey(nameof(EventId))]
    public Event? Event { get; set; }

    public int EmployeeId { get; set; }

    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }

    [Required]
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    [Required]
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Registered;

    public DateTime? CheckInTime { get; set; }

    [Required(ErrorMessage = "QR code token is required")]
    [MaxLength(255, ErrorMessage = "QR code token should not be more than 255 characters")]
    public string QrCodeToken { get; set; } = string.Empty;
}
