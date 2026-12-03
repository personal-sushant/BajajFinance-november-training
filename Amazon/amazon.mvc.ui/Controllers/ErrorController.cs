using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace amazon.mvc.ui.Controllers;

public sealed class ErrorController : Controller
{
    [Route("Error")]
    public IActionResult Index()
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        // Log the complete exception through the configured ASP.NET Core logger.
        if (exceptionFeature?.Error is Exception exception)
        {
            HttpContext.RequestServices
                .GetRequiredService<ILogger<ErrorController>>()
                .LogError(exception, "Unhandled exception while processing {Path}", exceptionFeature.Path);
        }

        return Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "An unexpected error occurred.");
    }
}
