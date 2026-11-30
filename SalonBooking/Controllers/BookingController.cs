using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SalonBooking.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        public IActionResult Index() => View("ComingSoon", "Запази час");
    }
}
