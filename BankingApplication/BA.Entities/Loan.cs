using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class Loan
{
    [Key]
    public int LoanId { get; set; }

    public decimal LoanAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public DateTime ApplicationDate { get; set; }

    public string Status { get; set; } = "Pending";

    public int CustomerId { get; set; }

    public int LoanTypeId { get; set; }

    public Customer Customer { get; set; } = null!;

    public LoanType LoanType { get; set; } = null!;
}
