using System.ComponentModel.DataAnnotations;

namespace SalonBooking.ViewModels;

public class RegisterViewModel {

    [Required(ErrorMessage = "Имената са задължителни.")]
    [StringLength(100, ErrorMessage = "Имената могат да са до 100 символа.")]
    [Display(Name = "Имена")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail адресът е задължителен.")]
    [EmailAddress(ErrorMessage = "Въведете валиден e-mail адрес.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Паролата е задължителна.")]
    [StringLength(100, ErrorMessage = "Паролата трябва да е поне 6 символа.")]
    [DataType(DataType.Password)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Потвърдете паролата.")]
    [Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
    [DataType(DataType.Password)]
    [Display(Name = "Потвърждение на паролата")]
    public string ConfirmPassword {  get; set; } = string.Empty;
}
