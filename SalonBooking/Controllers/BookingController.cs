using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;
using System.Security.Claims;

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
        public IActionResult Index(int? year, int? month, int? serviceId)
        {
            var employees = _context.Employees.ToList();
            var appointments = _context.Appointments.ToList();
            DateTime selectedMonth;
            DateTime currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);



            if (year == null || month == null || month < 1 || month > 12 || year < 2026)
            {
                selectedMonth = currentMonth;
            }
            else
            {
                selectedMonth = new DateTime(year.Value, month.Value, 1);
            }
            if (selectedMonth < currentMonth)
            {
                selectedMonth = currentMonth;
                ViewBag.ErrorMessage = "Не можете да преглеждате предишни месеци!";
            }

            ViewBag.Appointments = appointments;
            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.ServiceId = serviceId;

            return View(employees);
        }

        [HttpGet("Booking/Create")]
        //[Bind("Id, ClientId, ServiceId, EmployeeId, StartTime, EndTime, Status, SpecialNotes, TotalPrice, CreationTime")] Appointment appointment
        public IActionResult Create(int? year, int? month, int? day, int? serviceId)
        {
            var employees = _context.Employees
            .Where(employee => employee.IsActive)
            .Where(employee => employee.EmployeeServices.Any(es => es.ServiceId == serviceId))
            .ToList();

            var appointments = _context.Appointments.ToList();

            DateTime startTime;
            
            if (year == null || month == null || day == null)
            {
                startTime = DateTime.Now;
            }
            else
            {
                startTime = new DateTime(year.Value, month.Value, day.Value);
            }

            // извеждане на грешка ако потребителят се опита да запази час за услуга, без избрана услуга
            if (serviceId == null)
            {
                ViewBag.ErrorMessage = "Невалидна услуга, моля върнете се и изберете наново!";
                //ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");
                ViewData["EmployeeId"] = new SelectList(employees, "Id", "FullName");
                ViewBag.StartTime = startTime;
                return View();
            }

            // извеждане на грешка ако се опитаме да запазим час в предишен ден
            if (startTime.Date < DateTime.Today)
            {
                ViewBag.ErrorMessage = "Не можете да запазвате часове в изминали дни!";
                //ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");
                ViewData["EmployeeId"] = new SelectList(employees, "Id", "FullName");
                ViewBag.StartTime = startTime;
                return View();
            }

            ViewData["EmployeeId"] = new SelectList(employees, "Id", "FullName");
            //ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");

            ViewBag.StartTime = startTime;
            ViewBag.Employees = employees;
            ViewBag.Appointments = appointments;
            ViewBag.ServiceId = serviceId;


            return View();
        }

        [HttpPost("Booking/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int? year, int? month, int? day, TimeSpan selectedTime, Appointment appointment)
        {

            var employees = _context.Employees
                .Where(employee => employee.IsActive)
                .Where(employee => employee.EmployeeServices.Any(es => es.ServiceId == appointment.ServiceId))
                .ToList();

            var appointments = _context.Appointments.ToList();
            var services = _context.Services.ToList();
            var service = services.FirstOrDefault(s => s.Id == appointment.ServiceId);
            var employee = employees.FirstOrDefault(e => e.Id == appointment.EmployeeId);
            


            DateTime startTime;
            DateTime endTime;
            if (year == null || month == null || day == null) startTime = DateTime.Now;
            else { startTime = new DateTime(year.Value, month.Value, day.Value).Add(selectedTime); }


            // извеждане на грешка ако служител не е намерен
            if (employee == null)
            {
                ViewBag.ErrorMessage = "Служителят не е намерен!";
                //ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");
                ViewData["EmployeeId"] = new SelectList(employees, "Id", "FullName", appointment.EmployeeId);
                ViewBag.StartTime = startTime;
                return View(appointment);
            }

            // извеждане на грешка ако се опитаме да запазим час в предишен ден
            if (startTime.Date < DateTime.Today)
            {
                ViewBag.ErrorMessage = "Не можете да запазвате часове в изминали дни!";
                //ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");
                ViewData["EmployeeId"] = new SelectList(employees, "Id", "FullName", appointment.EmployeeId);
                ViewBag.StartTime = startTime;
                return View(appointment);
            }

            int duration = service.DurationMinutes;
            endTime = startTime.AddMinutes(duration);

            bool isEmployeeBusy = _context.Appointments.Any(a =>
                a.EmployeeId == employee.Id &&
                a.StartTime < endTime &&
                a.EndTime > startTime);

            var employeeAppointments = _context.Appointments
                .Where(a => a.EmployeeId == employee.Id &&a.StartTime.Date == startTime.Date)
                .OrderBy(a => a.StartTime)
                .ToList();

            // извеждане на грешка за опит да се запази час във вече изминал такъв (например сега е 19:00, а някой се опитва да запази в 18:45)
            if (startTime <= DateTime.Now)
            {
                ViewBag.ErrorMessage = "Не можете да записвате часове във вече изминал час! Моля, изберете друг час.";
                ViewBag.StartTime = startTime;
                ViewData["EmployeeId"] = new SelectList(employees, "Id", "FullName", appointment.EmployeeId);
                //ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");
                return View(appointment);
            }


            // извеждане на грешка за припокриване на часове (например имаме 2 часа: 11:30-12:00 и 11:15-11:45)
            if (isEmployeeBusy)
            {
                ViewBag.ErrorMessage = "Избраното време се припокрива с друг записан час, моля изберете друг час!";
                ViewBag.StartTime = startTime;
                ViewBag.EmployeeAppointments = employeeAppointments;
                ViewBag.ServiceId = appointment.ServiceId;
                ViewData["EmployeeId"] = new SelectList(employees, "Id", "FullName", appointment.EmployeeId);
                //ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");

                return View(appointment);
            }

            // проверка и извеждане на грешка дали избрания час съвпада с работното време на салона
            if (selectedTime < new TimeSpan(9, 0, 0) || selectedTime > new TimeSpan(18, 0, 0))
            {
                ViewBag.ErrorMessage = "Работното време е от 9:00 до 18:00, изберете подходящо време!";
                ViewBag.StartTime = startTime;
                ViewData["EmployeeId"] = new SelectList(employees, "Id", "FullName", appointment.EmployeeId);
                //ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");
                return View(appointment);
            }

            // Преизчисляване на началния час ако крайното време надвишава 18:00
            if(endTime.TimeOfDay > new TimeSpan(18, 0, 0)){
                startTime = startTime.AddMinutes(-duration);
                endTime = startTime.AddMinutes(duration);
            }

            

            appointment.ClientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            appointment.EmployeeId = employee.Id;
            appointment.ServiceId = service.Id;
            appointment.StartTime = startTime;
            appointment.EndTime = endTime;
            appointment.TotalPrice = service.Price;
            appointment.Status = AppointmentStatus.Pending;

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Services");

        }

        
    }
}
