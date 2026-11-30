using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SalonBooking.Controllers
{
    [AllowAnonymous]
    public class ServicesController : Controller
    {
        public IActionResult Index() => View("ComingSoon", "Услуги");
    }
}
