using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using SalonBooking.Models;
using SalonBooking.ViewModels.Home;
using System.Diagnostics;

namespace SalonBooking.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomePageViewModel
        {
            FeaturedServices = await _db.Services
                .AsNoTracking()
                .OrderBy(service => service.Name)
                .Take(4)
                .ToListAsync(),

            FeaturedEmployees = await _db.Employees
                .Where(employee => employee.IsActive)
                .Include(employee => employee.EmployeeServices)
                    .ThenInclude(employeeService => employeeService.Service)
                .AsNoTracking()
                .OrderBy(employee => employee.FullName)
                .Take(3)
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
