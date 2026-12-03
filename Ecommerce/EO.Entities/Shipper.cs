
using System.ComponentModel.DataAnnotations;

namespace EO.Entities;

public class Shipper
{
    [Key]
    public int ShipperId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string ShipperName { get; set; } = string.Empty;

    [Phone]
    [StringLength(15)]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    // Navigation property
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}