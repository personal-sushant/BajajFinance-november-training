using EO.Services;
using Microsoft.AspNetCore.Mvc;

namespace EO.WebUI.Controllers;

public class ProductController : Controller
{
    private readonly ProductService _productService;

    public ProductController(ProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllAsync();

        return View(products);
    }

    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetDetailsAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        return View("Details", product);
    }
}