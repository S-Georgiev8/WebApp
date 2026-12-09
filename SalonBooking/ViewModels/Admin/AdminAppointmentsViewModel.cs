using Microsoft.AspNetCore.Mvc.Rendering;
using SalonBooking.Models;

namespace SalonBooking.ViewModels;

public class AdminAppointmentsViewModel
{
    public DateTime? Date { get; set; }
    public int? EmployeeId { get; set; }

    public SelectList Employees { get; set; } = null!;

    public List<Appointment> Appointments { get; set; } = new();
}
