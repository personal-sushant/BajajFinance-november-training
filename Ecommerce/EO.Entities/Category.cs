using System.ComponentModel.DataAnnotations;

namespace EO.Entities;

public class Category
{

	[Key]
	public int CategoryId { get; set; }

	[Required]
	[StringLength(100, MinimumLength = 3)]
	public string CategoryName { get; set; } = string.Empty;

	[StringLength(500)]
	public string? Description { get; set; }

	// Navigation property
	public ICollection<Product> Products { get; set; }= new List<Product>();
}