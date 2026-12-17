using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;

namespace SalonBooking.Controllers
{
    /// <summary>
    /// Публичен списък с услуги и административни действия за тяхното управление.
    /// </summary>
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ServicesController(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Показва услугите и позволява търсене по име без значение от главни и малки букви.
        /// </summary>
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search)
        {
            // Зареждаме услугите преди филтрирането, за да приложим търсенето
            // без значение от главни и малки букви в .NET.
            var services = await _db.Services.AsNoTracking().OrderBy(s => s.Name).ToListAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                services = services.Where(s => s.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            }
            ViewData["Search"] = search;

            return View(services);
        }

        /// <summary>
        /// Показва празната форма за добавяне на услуга.
        /// </summary>
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new Service());
        }

        /// <summary>
        /// Валидира и записва нова услуга.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service service)
        {
            if (!ModelState.IsValid)
                return View(service);

            _db.Services.Add(service);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Услугата е добавена.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Зарежда съществуваща услуга за редактиране.
        /// </summary>
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _db.Services.FindAsync(id);

            if (service == null)
                return NotFound();

            return View(service);
        }

        /// <summary>
        /// Записва промените по услугата след проверка на подадените данни.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            // Приемаме само полетата, които формата разрешава да бъдат редактирани.
            [Bind("Id,Name,Description,Price,DurationMinutes")] Service input)
        {
            if (id != input.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(input);

            var service = await _db.Services.FindAsync(id);

            if (service == null)
                return NotFound();

            service.Name = input.Name;
            service.Description = input.Description;
            service.Price = input.Price;
            service.DurationMinutes = input.DurationMinutes;

            await _db.SaveChangesAsync();

            TempData["Success"] = "Услугата е обновена.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Изтрива услугата само ако няма часове, свързани с нея.
        /// </summary>
        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _db.Services.FindAsync(id);

            if (service == null)
                return NotFound();

            var hasAppointments = await _db.Appointments
                .AnyAsync(a => a.ServiceId == id);

            if (hasAppointments)
            {
                TempData["Error"] =
                    "Услугата има записани часове и не може да бъде изтрита";
                return RedirectToAction(nameof(Index));
            }

            _db.Services.Remove(service);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Услугата е изтрита.";
            return RedirectToAction(nameof(Index));
        }
    }
}
