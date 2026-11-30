using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SalonBooking.Controllers
{
    [Authorize]
    public class MyAppointmentsController : Controller
    {
        public IActionResult Index() => View("ComingSoon", "Моите часове");
    }
}
