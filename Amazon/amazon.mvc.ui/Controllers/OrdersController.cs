using System.Security.Claims;
using amazon.dal;
using amazon.mvc.ui.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace amazon.mvc.ui.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly AmazonDbContext _dbContext;
    private static readonly string[] DeliveryStatuses = ["Pending", "Confirmed", "Shipped", "Delivered", "Cancelled"];

    public OrdersController(AmazonDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var orders = await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDateUtc)
            .ToListAsync();

        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ServiceFilter(typeof(CancelOrderFilter))]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var order = await _dbContext.Orders
            .FirstAsync(o => o.OrderId == id && o.UserId == userId);

        order.DeliveryStatus = "Cancelled";
        await _dbContext.SaveChangesAsync();
        TempData["OrderMessage"] = "Your order was cancelled.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Admin()
    {
        var orders = await _dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDateUtc)
            .ToListAsync();
        ViewBag.DeliveryStatuses = DeliveryStatuses;
        return View(orders);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDeliveryStatus(int id, string deliveryStatus)
    {
        if (!DeliveryStatuses.Contains(deliveryStatus, StringComparer.OrdinalIgnoreCase))
            return BadRequest("Invalid delivery status.");

        var order = await _dbContext.Orders.FindAsync(id);
        if (order == null)
            return NotFound();

        order.DeliveryStatus = DeliveryStatuses.First(s =>
            string.Equals(s, deliveryStatus, StringComparison.OrdinalIgnoreCase));
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Admin));
    }
}
