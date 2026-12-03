using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class Card
{
    [Key]
    public int CardId { get; set; }

    public string CardNumber { get; set; } = "";

    public string CardType { get; set; } = "";
    // Debit or Credit

    public DateTime ExpiryDate { get; set; }

    public bool IsActive { get; set; } = true;

    public int AccountId { get; set; }

    public Account Account { get; set; } = null!;
}
