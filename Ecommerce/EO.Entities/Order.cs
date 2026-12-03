 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EO.Entities;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    [Required]
    public DateTime OrderDate { get; set; }

    public DateTime? ShippedDate { get; set; }

    [Required]
    [StringLength(30)]
    public string OrderStatus { get; set; } = "Pending";

    [Range(0, 100000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    // Foreign keys
    [Required]
    public int CustomerId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    public int? ShipperId { get; set; }

    // Navigation properties
    public Customer? Customer { get; set; }

    public Employee? Employee { get; set; }

    public Shipper? Shipper { get; set; }

    public ICollection<OrderDetails> OrderDetails { get; set; }
        = new List<OrderDetails>();

    public Invoice? Invoice { get; set; }
}