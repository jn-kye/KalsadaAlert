using System.Text.Json;
using KalsadaAlert.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KalsadaAlert.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class PersonalDataModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : PageModel
{
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostDownloadAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        var personalData = new Dictionary<string, object?>
        {
            ["Id"] = user.Id,
            ["Email"] = user.Email,
            ["DisplayName"] = user.DisplayName,
            ["PhoneNumber"] = user.PhoneNumber,
            ["CreatedAtUtc"] = user.CreatedAt,
            ["DataPrivacyConsentAtUtc"] = user.ConsentAt
        };

        Response.Headers.TryAdd("Content-Disposition", "attachment; filename=KalsadaAlert-PersonalData.json");
        return new FileContentResult(JsonSerializer.SerializeToUtf8Bytes(personalData, new JsonSerializerOptions { WriteIndented = true }), "application/json");
    }

    public async Task<IActionResult> OnPostDeleteAsync(string? password)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        if (string.IsNullOrWhiteSpace(password) || !await userManager.CheckPasswordAsync(user, password))
        {
            ErrorMessage = "Incorrect password. Account was not deleted.";
            return Page();
        }

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            ErrorMessage = "Unable to delete account while linked hazard records exist.";
            return Page();
        }

        await signInManager.SignOutAsync();
        return Redirect("~/");
    }
}
