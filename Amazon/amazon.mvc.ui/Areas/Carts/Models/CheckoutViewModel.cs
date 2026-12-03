using System.ComponentModel.DataAnnotations;

namespace amazon.mvc.ui.Areas.Carts.Models;

public class CheckoutViewModel
{
    public string RazorpayKeyId { get; set; } = string.Empty;
    public string RazorpayOrderId { get; set; } = string.Empty;
    public long AmountInPaise { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Cgst { get; set; }
    public decimal Sgst { get; set; }
    public decimal Total { get; set; }
    public string Email { get; set; } = string.Empty;
}

public class BillingInputModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string State { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string PostalCode { get; set; } = string.Empty;
}
