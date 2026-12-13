using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;
using SalonBooking.ViewModels;

namespace SalonBooking.Controllers
{
    /// <summary>
    /// Публичен списък със служители и административно управление на екипа.
    /// </summary>
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EmployeesController(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Показва активните служители и услугите, които предлагат.
        /// </summary>
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var employees = await _db.Employees
                .Where(e=>e.IsActive)
                .Include(e => e.EmployeeServices)
                .ThenInclude(es => es.Service)
                .AsNoTracking()
                .OrderBy(e => e.FullName)
                .ToListAsync();

            return View(employees);

        }

        /// <summary>
        /// Показва всички служители на администратора, включително деактивираните.
        /// </summary>
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage() 
        { 
            var employees = await _db.Employees
                .Include(e => e.EmployeeServices)
                    .ThenInclude(es => es.Service)
                .AsNoTracking()
                .OrderBy(e => e.FullName)
                .ToListAsync();

            return View(employees);
        }

        /// <summary>
        /// Подготвя формата за нов служител и списъка с налични услуги.
        /// </summary>
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var model = new EmployeeFormViewModel();
            await PopularServicesAsync(model); 
            return View(model);
        }

        // Зарежда услугите, които се показват като отметки във формата.
        private async Task PopularServicesAsync(EmployeeFormViewModel model) 
        { 
            model.AvailableServices = await _db.Services
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .Select(s => new ServiceOptionViewModel
                {
                    Id = s.Id,
                    Name = s.Name
                })
                .ToListAsync();
        }

        /// <summary>
        /// Създава служител и връзките му към избраните услуги.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeFormViewModel model) 
        {
            if (!ModelState.IsValid) 
            { 
                await PopularServicesAsync(model);
                return View(model);
            }

            var services = await GetSelectedServiceAsync(model);

            if(services == null)
            {
                ModelState.AddModelError(nameof(model.SelectedServiceIds), "Избраните услуги са невалидни.");

                await PopularServicesAsync(model);
                return View(model);
            }

            var employee = new Employee
            {
                FullName = model.FullName.Trim(),
                IsActive = true,
            };

            foreach(var service in services)
            {
                employee.EmployeeServices.Add(new EmployeeService
                {
                    Employee = employee,
                    Service = service
                });
            }

            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Служителят е добавен.";
            return RedirectToAction(nameof(Manage));
        }

        // Проверява дали всички подадени ID-та съответстват на съществуващи услуги.
        private async Task<List<Service>?> GetSelectedServiceAsync(EmployeeFormViewModel model)
        {
            model.SelectedServiceIds = model.SelectedServiceIds
                // Премахваме повторени ID-та, преди да проверим избраните услуги.
                .Distinct()
                .ToList();

            var services = await _db.Services
                .Where(s => model.SelectedServiceIds.Contains(s.Id))
                .ToListAsync();
            // Отхвърляме заявката, ако някое подадено ID не съответства на услуга в базата.
            return services.Count == model.SelectedServiceIds.Count ? services : null;
        }

        /// <summary>
        /// Зарежда служителя и попълва формата с текущите му данни и услуги.
        /// </summary>
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _db.Employees 
                .Include(e => e.EmployeeServices)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            var model = new EmployeeFormViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                SelectedServiceIds = employee.EmployeeServices
                .Select(es => es.ServiceId)
                .ToList()
            };

            await PopularServicesAsync(model);
            return View(model);
        }

        /// <summary>
        /// Обновява данните на служителя и избора му от услуги.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeFormViewModel model)
        {
            if(id != model.Id)
            {
                return NotFound(); 
            }

            if (!ModelState.IsValid)
            {
                await PopularServicesAsync(model);
                return View(model);
            }

            var employee = await _db.Employees
                .Include(e => e.EmployeeServices)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return NotFound(); 
            }

            var services = await GetSelectedServiceAsync(model);

            if(services == null)
            {
                ModelState.AddModelError(nameof(model.SelectedServiceIds), "Избраните услуги са невалидни.");

                await PopularServicesAsync(model);
                return View(model);
            }

            employee.FullName = model.FullName.Trim();

            // Сравняваме новия и текущия избор, за да добавим или премахнем само променените връзки.
            var selectedIds = services.Select(s => s.Id).ToHashSet();
            var existingIds = employee.EmployeeServices.Select(es => es.ServiceId).ToHashSet();

            var linksToRemove = employee.EmployeeServices
                .Where(es => !selectedIds.Contains(es.ServiceId))
                .ToList();

            _db.EmployeeServices.RemoveRange(linksToRemove);

            foreach (var service in services.Where(s => !existingIds.Contains(s.Id)))
            {
                employee.EmployeeServices.Add(new EmployeeService
                {
                    EmployeeId = employee.Id,
                    ServiceId = service.Id
                });
            }

            await _db.SaveChangesAsync();

            TempData["Success"] = "Служителят е обновен.";
            return RedirectToAction(nameof(Manage));
        }

        /// <summary>
        /// Активира или деактивира служител според подадената стойност.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetActive(int id, bool isActive)
        {
            var employee = await _db.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            employee.IsActive = isActive;
            await _db.SaveChangesAsync();

            TempData["Success"] = isActive
                ? "Служителят е активиран."
                : "Служителят е деактивиран.";

            return RedirectToAction(nameof(Manage));
        }

        /// <summary>
        /// Изтрива служител само ако няма свързани часове.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _db.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            var hasAppointments = await _db.Appointments
                .AnyAsync(a => a.EmployeeId == id);

            if (hasAppointments)
            {
                TempData["Error"] =
                    "Служителят има записани часове и не може да бъде изтрит. Можете да го деактивирате.";
                return RedirectToAction(nameof(Manage));
            }

            var employeeServices = await _db.EmployeeServices
                .Where(es => es.EmployeeId == id)
                .ToListAsync();

            // Първо премахваме връзките към услугите, после служителя.
            _db.EmployeeServices.RemoveRange(employeeServices);
            _db.Employees.Remove(employee);

            await _db.SaveChangesAsync();

            TempData["Success"] = "Служителят е изтрит.";
            return RedirectToAction(nameof(Manage));
        }
    }
}
