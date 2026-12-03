using EO.Dal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EO.WebUI.Controllers;

public class OrderController : Controller
{
    private readonly FlipkartDbContext _dbContext;

    public OrderController(FlipkartDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<IActionResult> Index()
    {
        return GetAllData();
    }

    public async Task<IActionResult> GetAllData()
    {
        var orders = await _dbContext.Orders
            .AsNoTracking()
            .ToListAsync();

        return View("Index", orders);
    }

    public async Task<IActionResult> GetById(int id)
    {
        var order = await _dbContext.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.OrderId == id);

        if (order is null)
        {
            return NotFound();
        }

        return View("Details", order);
    }
}
