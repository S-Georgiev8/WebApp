using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SalonBooking.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        public IActionResult Index() => View("ComingSoon", "Справки");
    }
}
