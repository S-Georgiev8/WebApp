using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;
using SalonBooking.ViewModels;

namespace SalonBooking.Controllers;


/// <summary>
/// Справки за администратора: оборот и най-търсени услуги за избран период.
/// </summary>
[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _db;

    public ReportsController(ApplicationDbContext db)
    {
        _db = db;
    }


    /// <summary>
    /// Показва справката за периода [from, to]. По подразбиране: от началото на месеца до днес.
    /// Отменените часове не се броят. Приходът е само от потвърдените.
    /// </summary>
    
    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        var start = (from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)).Date;
        var end = (to ?? DateTime.Today).Date;

        var model = new ReportViewModel { From = start, To = end };

        if (start > end)
        {
            ModelState.AddModelError(string.Empty, "Началната дата трябва да е преди или равна на крайната.");
            return View(model);
        }

        // end.AddDays(1) с "<" включва целия последен ден (до 23:59:59).
        // SQLite няма тип decimal и EF Core не може да сумира decimal в базата,
        // затова първо зареждаме часовете (ToListAsync) и сумираме в паметта.

        var appointments = await _db.Appointments
            .Include(a => a.Service)
            .Where(a => a.StartTime >= start
            && a.StartTime < end.AddDays(1)
            && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync();

        var confirmed = appointments.Where(a => a.Status == AppointmentStatus.Confirmed).ToList();

        // Приходът е само от потвърдените: чакащите още може да се отменят.
        model.Turnover = confirmed.Sum(a => a.TotalPrice);
        model.ConfirmedCount = confirmed.Count;
        model.PendingCount = appointments.Count(a => a.Status == AppointmentStatus.Pending);

        model.TopServices = appointments
            .GroupBy(a => a.Service.Name)
            .Select(g => new ReportViewModel.ServiceStatRow
            {
                ServiceName = g.Key,
                ConfirmedCount = g.Count(a => a.Status == AppointmentStatus.Confirmed),
                PendingCount = g.Count(a => a.Status == AppointmentStatus.Pending),
                Revenue = g.Where(a => a.Status == AppointmentStatus.Confirmed).Sum(a => a.TotalPrice)
            })
            .OrderByDescending(r => r.TotalCount)
            .ThenBy(r => r.ServiceName)
            .ToList();

        return View(model);
    }
}
