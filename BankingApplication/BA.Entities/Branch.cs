using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class Branch
{
    [Key]
    public int BranchId { get; set; }

    [Required]
    [MaxLength(100)]
    public string BranchName { get; set; } = "";

    [Required]
    public string IFSCCode { get; set; } = "";

    public string City { get; set; } = "";

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();

    public ICollection<Account> Accounts { get; set; }
        = new List<Account>();
}
