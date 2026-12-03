using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [MaxLength(15)]
    public string PhoneNumber { get; set; } = "";

    public DateTime DateOfBirth { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Login credentials
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    // Navigation properties
    public Address? Address { get; set; }

    public ICollection<Account> Accounts { get; set; }
        = new List<Account>();

    public ICollection<Loan> Loans { get; set; }
        = new List<Loan>();

    public ICollection<Beneficiary> Beneficiaries { get; set; }
        = new List<Beneficiary>();
}
