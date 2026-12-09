namespace SalonBooking.ViewModels
{
    public class MyAppointmentsViewModel
    {
        public List<MyAppointmentItemViewModel> Upcoming { get; set; } = new();
        public List<MyAppointmentItemViewModel> Past { get; set; } = new();

    }
}
