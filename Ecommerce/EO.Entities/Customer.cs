using System.ComponentModel.DataAnnotations;

namespace EO.Entities;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(15)]
    public string? PhoneNumber { get; set; }

    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string City { get; set; } = string.Empty;

    [StringLength(50)]
    public string? State { get; set; }

    [StringLength(10)]
    public string? PostalCode { get; set; }

    // Navigation property
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}