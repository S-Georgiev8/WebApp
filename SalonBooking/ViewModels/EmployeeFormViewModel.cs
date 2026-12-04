using System.ComponentModel.DataAnnotations;

namespace SalonBooking.ViewModels
{
    public class EmployeeFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имената са задължителни.")]
        [StringLength(100)]
        [Display(Name = "Имена")]
        public string FullName { get; set; } = string.Empty;

        public List<int> SelectedServiceIds { get; set; } = new List<int>();

        public List<ServiceOptionViewModel> AvailableServices { get; set; } = new List<ServiceOptionViewModel>();
    }
}
