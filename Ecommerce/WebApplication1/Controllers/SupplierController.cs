using EO.Services;
using Microsoft.AspNetCore.Mvc;

namespace EO.WebUI.Controllers;

public class SupplierController : Controller
{
    private readonly SupplierService _supplierService;

    public SupplierController(SupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task<IActionResult> Index()
    {
        var suppliers = await _supplierService.GetAllAsync();

        return View(suppliers);
    }

    public async Task<IActionResult> GetById(int id)
    {
        var supplier = await _supplierService.GetDetailsAsync(id);

        if (supplier is null)
        {
            return NotFound();
        }

        return View("Details", supplier);
    }
}
