using SalonBooking.Models;

namespace SalonBooking.ViewModels.Home
{
    public class HomePageViewModel
    {
        public List<Service> FeaturedServices { get; set; } = new();
        public List<Employee> FeaturedEmployees { get; set; } = new();
    }
}
