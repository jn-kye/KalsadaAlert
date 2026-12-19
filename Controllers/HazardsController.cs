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
            var hasPreservedPhoto = !string.IsNullOrWhiteSpace(model.PreservedPhotoPath)
                && model.PreservedPhotoPath.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase);

            if (model.Photo is null && hasPreservedPhoto)
            {
                ModelState.Remove(nameof(model.Photo));
            }

            if (!ModelState.IsValid)
                return View(model);

            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            string? savedPhotoPath = hasPreservedPhoto ? model.PreservedPhotoPath : null;
            if (model.Photo is not null)
            {
                var uploadResult = await fileUploadService.SavePhotoAsync(model.Photo);
                if (!uploadResult.Success)
                {
                    ModelState.AddModelError(nameof(model.Photo), uploadResult.ErrorMessage ?? "Invalid photo upload.");
                    return View(model);
                }

                if (!string.IsNullOrWhiteSpace(savedPhotoPath))
                {
                    fileUploadService.DeletePhoto(savedPhotoPath);
                }

                savedPhotoPath = uploadResult.PhotoPath!;
                model.PreservedPhotoPath = savedPhotoPath;
            }

            if (string.IsNullOrWhiteSpace(savedPhotoPath))
            {
                ModelState.AddModelError(nameof(model.Photo), "Please upload a photo of the hazard.");
                return View(model);
            }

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

                    return View(model);
                }
            }

            try
            {
                var hazard = await hazardService.CreateHazardAsync(model, savedPhotoPath, userId);
                return RedirectToAction(nameof(Details), new { id = hazard.Id });
            }
            catch
            {
                fileUploadService.DeletePhoto(savedPhotoPath);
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

            var (success, _, errorMessage) = await hazardService.ConfirmAsync(id, userId);
            if (!success)
            {
                TempData["ErrorMessage"] = errorMessage ?? "Unable to confirm this hazard.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
