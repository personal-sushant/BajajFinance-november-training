using amazon.dal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductController : ControllerBase
{
    private readonly AmazonDbContext _dbContext;

    public ProductController(AmazonDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var products = await _dbContext.Products
            .AsNoTracking()
            .Select(product => new ProductResponse(
                product.ProductId,
                product.ProductName,
                product.UnitPrice,
                product.Description,
                product.ManufacturingDate,
                product.MadeIn,
                product.ShoeType,
                product.Gender,
                product.WarrantyPeriod,
                product.ReturnPolicy,
                product.Quantity,
                product.Discount,
                product.Picture,
                product.CategoryId))
            .ToListAsync(cancellationToken);

        return Ok(products);
    }
}

public sealed record ProductResponse(
    int ProductId,
    string ProductName,
    double UnitPrice,
    string Description,
    DateTime ManufacturingDate,
    string MadeIn,
    string ShoeType,
    string? Gender,
    string WarrantyPeriod,
    string ReturnPolicy,
    int Quantity,
    int Discount,
    string? Picture,
    int CategoryId);
