using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalonBooking.Models;
using SalonBooking.ViewModels;

namespace SalonBooking.Controllers;

/// <summary>
/// Регистрация, вход, изход и страницата "Достъп отказан".
/// </summary>
public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    // -----Вход-----

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) {
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Невалиден e-mail или парола.");
        return View(model);
    }

    // ----- Регистрация -----
    [HttpGet, AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel());
    }

    /// <summary>
    /// Създава нов клиент, дава му роля Client и го вписва автоматично.
    /// </summary>

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) {
            return View(model);
        }

        var user = new ApplicationUser
        {
            //E-mail-ът служи и като потребителско име, затова при вход се въвежда e-mail.
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var message in result.Errors.Select(TranslateError).Distinct())
                ModelState.AddModelError(string.Empty, message);
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, "Client");
        await _signInManager.SignInAsync(user, isPersistent: false);

        TempData["Success"] = "Регистрацията е успешна. Добре дошли!";
        return RedirectToAction("Index", "Home");
    }


    /// <summary>
    /// Превежда грешките на Identity на български по техния код.
    /// Непознатите кодове остават с оригиналното описание.
    /// </summary>
    private static string TranslateError(IdentityError error) => error.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Този e-mail вече е регистриран.",
        "InvalidEmail" => "Невалиден e-mail адрес.",
        "PasswordTooShort" => "Паролата е твърде кратка.",
        "PasswordRequiresDigit" => "Паролата трябва да съдържа поне една цифра.",
        "PasswordRequiresUpper" => "Паролата трябва да съдържа поне една главна буква.",
        "PasswordRequiresLower" => "Паролата трябва да съдържа поне една малка буква.",
        _ => error.Description
    };

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout ()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
