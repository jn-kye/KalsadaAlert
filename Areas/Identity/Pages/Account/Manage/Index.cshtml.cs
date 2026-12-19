using System.ComponentModel.DataAnnotations;
using KalsadaAlert.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KalsadaAlert.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class IndexModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : PageModel
{
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ConsentAt { get; set; }
    public string RoleLabel { get; set; } = "Citizen Account";
    public string Initials { get; set; } = "KA";

    [TempData]
    public string? StatusMessage { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [StringLength(50, ErrorMessage = "Display name cannot exceed 50 characters.")]
        [Display(Name = "Display Name")]
        public string? DisplayName { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }
    }

    private async Task LoadAsync(ApplicationUser user)
    {
        Email = user.Email ?? user.UserName ?? string.Empty;
        CreatedAt = user.CreatedAt;
        ConsentAt = user.ConsentAt;
        var isAdmin = await userManager.IsInRoleAsync(user, "Admin");
        RoleLabel = isAdmin ? "Admin Account" : "Citizen Account";

        var nameSource = string.IsNullOrWhiteSpace(user.DisplayName) ? Email : user.DisplayName;
        var parts = nameSource.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Initials = parts.Length >= 2
            ? $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[1][0])}"
            : (nameSource.Length >= 2 ? nameSource[..2].ToUpperInvariant() : "KA");

        Input = new InputModel
        {
            DisplayName = user.DisplayName,
            PhoneNumber = await userManager.GetPhoneNumberAsync(user)
        };
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return NotFound("Unable to load user.");

        await LoadAsync(user);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return NotFound("Unable to load user.");

        if (!ModelState.IsValid)
        {
            await LoadAsync(user);
            return Page();
        }

        user.DisplayName = string.IsNullOrWhiteSpace(Input.DisplayName) ? null : Input.DisplayName.Trim();
        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            StatusMessage = "Error: Unable to update display name.";
            return RedirectToPage();
        }

        var currentPhone = await userManager.GetPhoneNumberAsync(user);
        if (Input.PhoneNumber != currentPhone)
        {
            var phoneResult = await userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
            if (!phoneResult.Succeeded)
            {
                StatusMessage = "Error: Unable to update phone number.";
                return RedirectToPage();
            }
        }

        await signInManager.RefreshSignInAsync(user);
        StatusMessage = "Your profile has been updated.";
        return RedirectToPage();
    }
}
