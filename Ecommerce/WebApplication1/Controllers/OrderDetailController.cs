using EO.Dal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EO.WebUI.Controllers;

public class OrderDetailController : Controller
{
    private readonly FlipkartDbContext _dbContext;

    public OrderDetailController(FlipkartDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<IActionResult> Index()
    {
        return GetAllData();
    }

    public async Task<IActionResult> GetAllData()
    {
        var orderDetails = await _dbContext.OrderDetails
            .AsNoTracking()
            .ToListAsync();

        return View("Index", orderDetails);
    }

    public async Task<IActionResult> GetById(int? id)
    {
        if (id is null)
        {
            return await GetAllData();
        }

        var orderDetail = await _dbContext.OrderDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.OrderItemId == id.Value);

        if (orderDetail is null)
        {
            return NotFound();
        }

        return View("Details", orderDetail);
    }
}
