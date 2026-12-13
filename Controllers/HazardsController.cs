using KalsadaAlert.Models;
using KalsadaAlert.Services;
using KalsadaAlert.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KalsadaAlert.Controllers
{
    public class HazardsController(
        HazardService hazardService,
        FileUploadService fileUploadService,
        UserManager<ApplicationUser> userManager) : Controller
    {
        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new HazardCreateViewModel());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HazardCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (!model.ConfirmDuplicateOverride)
            {
                var duplicate = await hazardService.FindNearbyDuplicateAsync(
                    model.HazardType,
                    model.Latitude!.Value,
                    model.Longitude!.Value);

                if (duplicate is not null)
                {
                    var distanceMeters = (int)Math.Round(duplicate.Value.DistanceMeters);
                    ViewBag.DuplicateHazardId = duplicate.Value.Hazard.Id;
                    ViewBag.DuplicateDistanceMeters = distanceMeters;
                    ViewBag.DuplicateLocationNote = duplicate.Value.Hazard.LocationNote;
                    ViewBag.DuplicateStatus = duplicate.Value.Hazard.Status.ToString();

                    ModelState.AddModelError(
                        string.Empty,
                        $"A similar open report was found ~{distanceMeters}m away (Report #{duplicate.Value.Hazard.Id}). " +
                        "Please review the existing report or confirm this is a separate issue to submit anyway.");

                    return View(model);
                }
            }

            var uploadResult = await fileUploadService.SavePhotoAsync(model.Photo);
            if (!uploadResult.Success)
            {
                ModelState.AddModelError(nameof(model.Photo), uploadResult.ErrorMessage ?? "Invalid photo upload.");
                return View(model);
            }

            try
            {
                var hazard = await hazardService.CreateHazardAsync(model, uploadResult.PhotoPath!, userId);
                TempData["SuccessMessage"] = "Hazard report submitted successfully.";
                return RedirectToAction(nameof(Details), new { id = hazard.Id });
            }
            catch
            {
                fileUploadService.DeletePhoto(uploadResult.PhotoPath);
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var currentUserId = userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            var viewModel = await hazardService.GetHazardDetailsAsync(id, currentUserId, isAdmin);
            if (viewModel is null)
                return NotFound();

            return View(viewModel);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyReports()
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var reports = await hazardService.GetCitizenReportsAsync(userId);
            return View(reports);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(int id)
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var (success, errorMessage) = await hazardService.WithdrawHazardAsync(id, userId);
            if (success)
                TempData["SuccessMessage"] = "Your hazard report has been withdrawn.";
            else
                TempData["ErrorMessage"] = errorMessage ?? "Unable to withdraw report.";

            return RedirectToAction(nameof(MyReports));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var (success, autoVerified, errorMessage) = await hazardService.ConfirmAsync(id, userId);
            if (success)
            {
                TempData["SuccessMessage"] = autoVerified
                    ? "Confirmation recorded! This hazard has reached 3 confirmations and is now Verified."
                    : "Thank you! Your confirmation has been recorded.";
            }
            else
            {
                TempData["ErrorMessage"] = errorMessage ?? "Unable to confirm this hazard.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
