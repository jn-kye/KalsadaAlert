using System.ComponentModel.DataAnnotations;
using KalsadaAlert.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KalsadaAlert.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class EmailModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : PageModel
{
    public string Email { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Please enter a new email address.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string NewEmail { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        Email = user.Email ?? string.Empty;
        Input = new InputModel { NewEmail = Email };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        Email = user.Email ?? string.Empty;

        if (!ModelState.IsValid)
        {
            ErrorMessage = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Invalid email address.";
            return Page();
        }

        var trimmed = Input.NewEmail.Trim();
        if (string.Equals(trimmed, Email, StringComparison.OrdinalIgnoreCase))
        {
            ErrorMessage = "New email is the same as your current email.";
            return Page();
        }

        var existing = await userManager.FindByEmailAsync(trimmed);
        if (existing is not null && existing.Id != user.Id)
        {
            ErrorMessage = "That email address is already in use.";
            return Page();
        }

        var setEmail = await userManager.SetEmailAsync(user, trimmed);
        if (!setEmail.Succeeded)
        {
            ErrorMessage = setEmail.Errors.FirstOrDefault()?.Description ?? "Could not update email.";
            return Page();
        }

        var setUserName = await userManager.SetUserNameAsync(user, trimmed);
        if (!setUserName.Succeeded)
        {
            ErrorMessage = setUserName.Errors.FirstOrDefault()?.Description ?? "Could not update username.";
            return Page();
        }

        await signInManager.RefreshSignInAsync(user);
        return RedirectToPage();
    }
}
