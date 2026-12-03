 
using System.ComponentModel.DataAnnotations;

namespace EO.Entities;

public class Supplier
{
    [Key]
    public int SupplierId { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string SupplierName { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [Phone]
    [StringLength(15)]
    public string? PhoneNumber { get; set; }

    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string City { get; set; } = string.Empty;

    // Navigation property
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}