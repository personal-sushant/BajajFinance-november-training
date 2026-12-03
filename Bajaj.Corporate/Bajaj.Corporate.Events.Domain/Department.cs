using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bajaj.Corporate.Events.Domain;

public class Department
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    [ForeignKey(nameof(OrganizationId))]
    public Organization? Organization { get; set; }

    [Required(ErrorMessage = "Department name is required")]
    [MaxLength(100, ErrorMessage = "Department name should not be more than 100 characters")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Department code should not be more than 20 characters")]
    public string? Code { get; set; }

    public ICollection<Employee>? Employees { get; set; }
}
