namespace SalonBooking.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public string ClientId { get; set; } = string.Empty;
        public ApplicationUser Client { get; set; } = null;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null;

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null;

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        public string? SpecialNotes { get; set; }

        public decimal TotalPrice { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;

    }
}
