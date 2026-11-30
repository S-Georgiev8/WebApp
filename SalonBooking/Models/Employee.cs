using System.ComponentModel.DataAnnotations;

namespace SalonBooking.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Имената са задължителни.")]
        [StringLength(100)]
        [Display(Name = "Имена")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;

        public ICollection<EmployeeService> EmployeeServices { get; set; } = new List<EmployeeService>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
