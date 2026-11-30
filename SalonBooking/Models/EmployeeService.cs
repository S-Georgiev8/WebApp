namespace SalonBooking.Models
{
    public class EmployeeService
    {
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!; // Check later

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;
    }
}
