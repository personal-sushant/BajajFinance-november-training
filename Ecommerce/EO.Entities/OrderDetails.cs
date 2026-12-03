 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EO.Entities;

public class OrderDetails
{
    // Primary key
    [Key]
    public int OrderItemId { get; set; }

    // Foreign key
    public int OrderId { get; set; }

    public int ProductId { get; set; }

    [Range(1, 100000)]
    public int Quantity { get; set; }

    [Range(0.01, 10000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    // Discount percentage: 0 to 100
    [Range(0, 100)]
    [Column(TypeName = "decimal(5,2)")]
    public decimal Discount { get; set; }

    // Navigation properties
    [ForeignKey(nameof(OrderId))]
    public Order? Order { get; set; }

    public Product? Product { get; set; }
}