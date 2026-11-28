using System.ComponentModel.DataAnnotations;
using KalsadaAlert.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KalsadaAlert.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, ILogger<RegisterModel>
            logger)
            {
                _userManager = userManager;
                _signInManager = signInManager;
                _logger = logger;
            }
        
        [BindProperty]
        public InputModel Input { get; set; } = new();
        public String? ReturnUrl { get; set; }
        public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

        public class InputModel
        {
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;
            [StringLength(50, ErrorMessage = "Display name cannot exceed 50 characters.")]
            [Display(Name = "Display Name (Optional)")]
            public string? DisplayName { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} character long.",
            MinimumLength = 6)]

            [DataType(DataType.Password)]
            [Display (Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Confirm Password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.            ")]
            public string ConfirmPassword { get; set; } = string.Empty;

            [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the Data Privacy Notice to register.")]
            [Display(Name = "Data Privacy Consent")]
            public bool Consent { get; set; }
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (!Input.Consent)
            {
                ModelState.AddModelError("Input.Consent", "You must agree to the Data Privacy Notice to register.");
            }

            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = Input.Email,
                    Email = Input.Email,
                    DisplayName = string.IsNullOrWhiteSpace(Input.DisplayName) ? null : Input.DisplayName.Trim(),
                    ConsentAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, Input.Password);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password."); 
                    await _userManager.AddToRoleAsync(user, "Citizen"); //automatiaclly assign Citizen role to new registered users.
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return Page();
        }
    }
}