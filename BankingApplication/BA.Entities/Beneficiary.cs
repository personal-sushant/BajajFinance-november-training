using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class Beneficiary
{
    [Key]
    public int BeneficiaryId { get; set; }

    public string BeneficiaryName { get; set; } = "";

    public string BeneficiaryAccountNumber { get; set; } = "";

    public string IFSCCode { get; set; } = "";

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;
}