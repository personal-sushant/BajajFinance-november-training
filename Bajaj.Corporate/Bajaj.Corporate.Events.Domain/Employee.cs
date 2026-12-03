using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
 

namespace Bajaj.Corporate.Events.Domain;

[Index(nameof(UserId), IsUnique = true)]      // 1 employee - 1 user
[Index(nameof(EmployeeCode), IsUnique = true)]
public class Employee
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    public int OrganizationId { get; set; }

    [ForeignKey(nameof(OrganizationId))]
    public Organization? Organization { get; set; }

    public int DepartmentId { get; set; }

    [ForeignKey(nameof(DepartmentId))]
    public Department? Department { get; set; }

    [Required(ErrorMessage = "Employee code is required")]
    [MaxLength(50, ErrorMessage = "Employee code should not be more than 50 characters")]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required")]
    [MaxLength(150, ErrorMessage = "Full name should not be more than 150 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Designation is required")]
    [MaxLength(100, ErrorMessage = "Designation should not be more than 100 characters")]
    public string Designation { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<Event>? OrganizedEvents { get; set; }
    public ICollection<EventRegistration>? Registrations { get; set; }
    public ICollection<EventFeedback>? Feedbacks { get; set; }
}
