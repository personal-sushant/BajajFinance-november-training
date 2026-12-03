 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EO.Entities;

public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(15)]
    public string? PhoneNumber { get; set; }

    [Range(0, 10000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Salary { get; set; }

    [Required]
    public DateTime JoiningDate { get; set; }

    // Self-referencing foreign key
    public int? ManagerId { get; set; }

    // Navigation properties
    public Employee? Manager { get; set; }

    public ICollection<Employee> Subordinates { get; set; }
        = new List<Employee>();

    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}