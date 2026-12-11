using System.ComponentModel.DataAnnotations;

namespace SalonBooking.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(100, ErrorMessage = "Името може да е до 100 символа.")]
        [Display(Name = "Име")]
        public string Name { get; set; } = string.Empty;


        [StringLength(1000)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Цената е задължителна")]
        [Range(0.01,1000, ErrorMessage = "Цената трябва да е по-голяма от 0.")]
        [Display(Name = "Цена (&euro;)")]
        public decimal Price {  get; set; }


        [Required(ErrorMessage = "Продължителността е задължителна")]
        [Range(5, 1000, ErrorMessage = "Продължителността трябва да е между 5 и 1000 минути.")]
        [Display(Name = "Продължителност (мин.)")]
        public int DurationMinutes { get; set; }

        public ICollection<EmployeeService> EmployeeServices { get; set; } = new List<EmployeeService>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
