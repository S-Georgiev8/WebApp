using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;
using SalonBooking.ViewModels;

namespace SalonBooking.Controllers
{
    /// <summary>
    /// Показва и управлява часовете на влезлия клиент.
    /// </summary>
    [Authorize]
    public class MyAppointmentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public MyAppointmentsController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        /// <summary>
        /// Показва часовете само на текущия клиент, разделени на предстоящи и минали.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var clientId = _userManager.GetUserId(User);

            if (clientId == null)
            {
                return Challenge();
            }

            var now = DateTime.Now;

            var clientAppointments = _db.Appointments
            .AsNoTracking()
            .Where(a => a.ClientId == clientId);

            // Разделяме часовете по началния им момент, независимо от статуса им.
            var upcoming = await clientAppointments
            .Where(a => a.StartTime > now)
            .OrderBy(a => a.StartTime)
            .Select(a => new MyAppointmentItemViewModel
            {
                Id = a.Id,
                ServiceName = a.Service.Name,
                EmployeeName = a.Employee.FullName,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                Status = a.Status
            })
            .ToListAsync();

            var past = await clientAppointments
                .Where(a => a.StartTime <= now)
                .OrderByDescending(a => a.StartTime)
                .Select(a => new MyAppointmentItemViewModel
                {
                    Id = a.Id,
                    ServiceName = a.Service.Name,
                    EmployeeName = a.Employee.FullName,
                    StartTime = a.StartTime,
                    EndTime = a.EndTime,
                    Status = a.Status
                })
                .ToListAsync();

            return View(new MyAppointmentsViewModel
            {
                Upcoming = upcoming,
                Past = past
            });
        }

        /// <summary>
        /// Отменя бъдещ час, ако принадлежи на текущия клиент.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var clientId = _userManager.GetUserId(User);

            if (clientId == null)
                return Challenge();

            // Часът трябва да принадлежи на влезлия клиент.
            var appointment = await _db.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.ClientId == clientId);

            if (appointment == null)
                return NotFound();

            if (appointment.Status == AppointmentStatus.Cancelled)
            {
                TempData["Error"] = "Часът вече е отменен.";
                return RedirectToAction(nameof(Index));
            }

            if (appointment.StartTime <= DateTime.Now)
            {
                TempData["Error"] = "Не може да отмените час, който вече е започнал.";
                return RedirectToAction(nameof(Index));
            }

            appointment.Status = AppointmentStatus.Cancelled;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Часът е отменен.";
            return RedirectToAction(nameof(Index));
        }
    }
}
