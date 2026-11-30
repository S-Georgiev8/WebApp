using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SalonBooking.Controllers
{
    [AllowAnonymous]
    public class EmployeesController : Controller
    {
        public IActionResult Index() => View("ComingSoon", "Служители");
    }
}
