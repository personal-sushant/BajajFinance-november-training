using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class Account
{
    [Key]
    public int AccountId { get; set; }

    public string AccountNumber { get; set; } = "";

    public decimal Balance { get; set; }

    public DateTime OpeningDate { get; set; }

    public bool IsActive { get; set; } = true;

    // Foreign keys
    public int CustomerId { get; set; }

    public int BranchId { get; set; }

    public int AccountTypeId { get; set; }

    // Navigation properties
    public Customer Customer { get; set; } = null!;

    public Branch Branch { get; set; } = null!;

    public AccountType AccountType { get; set; } = null!;

    public ICollection<BankTransaction> Transactions { get; set; }
        = new List<BankTransaction>();

    public ICollection<Card> Cards { get; set; }
        = new List<Card>();
}
