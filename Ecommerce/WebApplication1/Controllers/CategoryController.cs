using EO.Services;
using Microsoft.AspNetCore.Mvc;

namespace EO.WebUI.Controllers;

public class CategoryController : Controller
{
    private readonly CategoryService _categoryService;

    public CategoryController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync();

        return View(categories);
    }

    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetDetailsAsync(id);

        if (category is null)
        {
            return NotFound();
        }

        return View("Details", category);
    }
}