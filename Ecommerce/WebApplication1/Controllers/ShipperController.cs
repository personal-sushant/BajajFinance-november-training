using EO.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EO.WebUI.Controllers;

public class ShipperController : Controller
{
    private readonly ShipperService _shipperService;

    public ShipperController(ShipperService shipperService)
    {
        _shipperService = shipperService;
    }

    public async Task<IActionResult> Index()
    {
        var shippers = await _shipperService.GetAllAsync();

        return View(shippers);
    }

    public async Task<IActionResult> GetById(int id)
    {
        var shipper = await _shipperService.GetDetailsAsync(id);

        if (shipper is null)
        {
            return NotFound();
        }

        return View("Details", shipper);
    }
}
