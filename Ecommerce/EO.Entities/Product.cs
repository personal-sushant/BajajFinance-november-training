using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EO.Entities;

public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string SKU { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, 10000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    // Foreign keys
    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int SupplierId { get; set; }

    // Navigation properties
    public Category? Category { get; set; }

    public Supplier? Supplier { get; set; }

    public ICollection<OrderDetails> OrderDetails { get; set; }
        = new List<OrderDetails>();
}