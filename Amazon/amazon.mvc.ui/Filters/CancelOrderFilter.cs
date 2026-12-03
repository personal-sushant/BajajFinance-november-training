using System.Security.Claims;
using amazon.dal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace amazon.mvc.ui.Filters;

public sealed class CancelOrderFilter : IActionFilter
{
    private readonly AmazonDbContext _dbContext;

    public CancelOrderFilter(AmazonDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var id = context.ActionArguments.TryGetValue("id", out var value) && value is int orderId
            ? orderId
            : 0;
        var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (id <= 0 || string.IsNullOrWhiteSpace(userId))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var order = _dbContext.Orders.AsNoTracking()
            .FirstOrDefault(o => o.OrderId == id && o.UserId == userId);

        if (order == null)
        {
            context.Result = new NotFoundResult();
            return;
        }

        if (string.Equals(order.DeliveryStatus, "Shipped", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(order.DeliveryStatus, "Delivered", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new BadRequestObjectResult("Shipped or delivered orders cannot be cancelled.");
            return;
        }

        if (!string.Equals(order.DeliveryStatus, "Pending", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(order.DeliveryStatus, "Confirmed", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new BadRequestObjectResult("This order cannot be cancelled in its current state.");
            return;
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
