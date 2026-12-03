using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace amazon.mvc.ui.Areas.Customers.Controllers;

[Area("Customers")]
[Authorize]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Orders", new { area = "" });
    }
}
