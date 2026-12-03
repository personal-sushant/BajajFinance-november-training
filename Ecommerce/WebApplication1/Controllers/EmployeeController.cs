using EO.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EO.WebUI.Controllers;

public class EmployeeController : Controller
{
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _employeeService.GetAllAsync();

        return View(employees);
    }

    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetDetailsAsync(id);

        if (employee is null)
        {
            return NotFound();
        }

        return View("Details", employee);
    }
}