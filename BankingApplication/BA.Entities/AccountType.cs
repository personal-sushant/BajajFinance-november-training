using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class AccountType
{
    [Key]
    public int AccountTypeId { get; set; }

    public string TypeName { get; set; } = "";

    public decimal MinimumBalance { get; set; }

    public ICollection<Account> Accounts { get; set; }
        = new List<Account>();
}
