using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SalonBooking.Controllers;

/// <summary>
/// Показва страниците за грешки (404, 500). Извиква се от UseStatusCodePagesWithReExecute
/// и UseExceptionHandler в Program.cs.
/// </summary>
[AllowAnonymous]
public class ErrorController : Controller
{
    public IActionResult Index(int id)
    {
        if (id < 400 || id > 599) { // Показавме обща грешка ако не е Error
            id = 500;
        }

        Response.StatusCode = id;
        return View(id);
    }
}
