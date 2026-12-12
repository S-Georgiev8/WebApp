using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;
using SalonBooking.ViewModels;
using System.Runtime.InteropServices;

namespace SalonBooking.Controllers;


/// <summary>
/// Всички часове за администратора: филтри по дата и служител, потвърждаване и отмяна.
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminAppointmentsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminAppointmentsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(DateTime? date, int? employeeId)
    {
        var query = _db.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Include(a => a.Employee)
            .AsQueryable();

        if (date.HasValue)
        {
            var dayStart = date.Value.Date;
            var dayEnd = dayStart.AddDays(1);
            query = query.Where(a => a.StartTime >= dayStart && a.StartTime <= dayEnd);
        }

        if (employeeId.HasValue)
        {
            query = query.Where(a => a.EmployeeId == employeeId.Value);
        }

        var employees = await _db.Employees.OrderBy(e => e.FullName).ToListAsync();

        var model = new AdminAppointmentsViewModel
        {
            Date = date,
            EmployeeId = employeeId,
            Employees = new SelectList(employees, "Id", "FullName", employeeId),
            Appointments = await query.OrderBy(a => a.StartTime).ToListAsync()
        };

        return View(model);
    }


    /// <summary>
    /// Потвърждава час. Позволено е само от статус Pending.
    /// </summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmAppointment(int id, DateTime? date, int? employeeId)
    {
        var appointment = await _db.Appointments.FindAsync(id);

        if (appointment == null)
        {
            TempData["Error"] = "Часът не е намерен.";
        }
        else if (appointment.Status != AppointmentStatus.Pending)
        {
            TempData["Error"] = "Може да се потвърди само чакащ час.";
        }
        else
        {
            appointment.Status = AppointmentStatus.Confirmed;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Часът е потвърден.";
        }

        return RedirectToAction(nameof(Index), new { date = date?.ToString("yyyy-MM-dd"), employeeId });
    }


    /// <summary>
    /// Отменя час. Позволено е от Pending и Confirmed; отмененият час е краен.
    /// </summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelAppointment(int id, DateTime? date, int? employeeId)
    {
        var appointment = await _db.Appointments.FindAsync(id);

        if (appointment == null)
        {
            TempData["Error"] = "Часът не е намерен.";
        }
        else if (appointment.Status == AppointmentStatus.Cancelled)
        {
            TempData["Error"] = "Часът вече е отменен.";
        }
        else
        {
            appointment.Status = AppointmentStatus.Cancelled;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Часът е отменен.";
        }

        return RedirectToAction(nameof(Index), new { date = date?.ToString("yyyy-MM-dd"), employeeId });
    }
}
