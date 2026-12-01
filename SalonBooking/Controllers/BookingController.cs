using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonBooking.Data;
using SalonBooking.Models;

namespace SalonBooking.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(int? year, int? month)
        {
            var employees = _context.Employees.ToList();
            var appointments = _context.Appointments.ToList();
            DateTime selectedMonth;




            if (year == null && month == null)
            {
                selectedMonth = DateTime.Now;
            }
            else
            {
                selectedMonth = new DateTime(year.Value, month.Value, 1);
            }
            if (selectedMonth < new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1))
            {
                selectedMonth = DateTime.Now;
                ViewBag.ErrorMessage = "Не можете да преглеждате предишни месеци!";
            }

            ViewBag.Appointments = appointments;
            ViewBag.SelectedMonth = selectedMonth;

            return View(employees);
        }
    }
}
