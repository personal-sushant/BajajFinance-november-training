using amazon.domain;

namespace amazon.mvc.ui.Areas.Products.Models;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();

    public string? Search { get; set; }
    public string? ProductName { get; set; }
    public string? Description { get; set; }
    public string? MadeIn { get; set; }
    public string? ShoeType { get; set; }
    public string? Gender { get; set; }
    public string? WarrantyPeriod { get; set; }
    public string? ReturnPolicy { get; set; }
    public int? CategoryId { get; set; }
    public double? MinPrice { get; set; }
    public double? MaxPrice { get; set; }
    public int? MinQuantity { get; set; }
    public int? MaxQuantity { get; set; }
    public int? MinDiscount { get; set; }
    public int? MaxDiscount { get; set; }
    public DateTime? ManufacturedFrom { get; set; }
    public DateTime? ManufacturedTo { get; set; }
    public string Sort { get; set; } = "name-asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
    public int TotalItems { get; set; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalItems / (double)PageSize));
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
