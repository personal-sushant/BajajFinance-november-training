using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class LoanType
{
    [Key]
    public int LoanTypeId { get; set; }

    public string LoanName { get; set; } = "";

    public decimal InterestRate { get; set; }

    public ICollection<Loan> Loans { get; set; }
        = new List<Loan>();
}