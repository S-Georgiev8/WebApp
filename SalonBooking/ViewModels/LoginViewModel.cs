using System.ComponentModel.DataAnnotations;

namespace SalonBooking.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "E-mail адресът е задължителен.")]
        [EmailAddress(ErrorMessage = "Въведете валиден e-mail адрес.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Паролата е задължителна.")]
        [DataType(DataType.Password)]
        [Display(Name = "Парола")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Запомни ме")]
        public bool RememberMe { get; set; }
    }
}
