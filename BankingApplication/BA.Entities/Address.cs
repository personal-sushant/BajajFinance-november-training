using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class Address
{
    [Key]
    public int AddressId { get; set; }

    [Required]
    public string Street { get; set; } = "";

    [Required]
    public string City { get; set; } = "";

    [Required]
    public string State { get; set; } = "";

    [Required]
    public string Pincode { get; set; } = "";

    // Foreign key
    public int CustomerId { get; set; }

    // Navigation property
    public Customer Customer { get; set; } = null!;
}