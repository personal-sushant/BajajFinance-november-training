using EO.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EO.WebUI.Controllers;

public class CustomerController : Controller
{
    private readonly CustomerService _customerService;

    public CustomerController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _customerService.GetAllAsync();

        return View(customers);
    }

    public async Task<IActionResult> GetById(int id)
    {
        var customer = await _customerService.GetDetailsAsync(id);

        if (customer is null)
        {
            return NotFound();
        }

        return View("Details", customer);
    }
}
