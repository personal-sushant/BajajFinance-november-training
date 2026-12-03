using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BA.Entities;

public class BankTransaction
{
    [Key]
    public int TransactionId { get; set; }

    public decimal Amount { get; set; }

    public DateTime TransactionDate { get; set; }

    public string TransactionType { get; set; } = "";
    // Deposit, Withdrawal, Transfer

    public string? Description { get; set; }

    public int AccountId { get; set; }

    // For transfers, destination account is populated.
    public int? DestinationAccountId { get; set; }

    public Account Account { get; set; } = null!;

    public Account? DestinationAccount { get; set; }
}
