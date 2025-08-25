using CleanSync.Identity.Application.Services;
using CleanSync.WebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanSync.WebApp.Controllers
{
    [Authorize] // This will automatically check for valid JWT token
    public class WorkerController : Controller
    {
        private readonly ILogger<WorkerController> _logger;
        private readonly CleanSync.WebApp.Services.UserService _userService;



        public WorkerController(ILogger<WorkerController> logger, CleanSync.WebApp.Services.UserService userService)
        {
            _logger = logger;
            _userService = userService;

        }

        public async Task<IActionResult> Dashboard()
        {
            try
            {
                // Get user information from JWT claims
                var workerId = GetCurrentUserId();
                var userType = GetUserType();
                var userName = User.Identity?.Name ?? "Worker";

                _logger.LogInformation($"Worker Dashboard accessed by: {userName} (ID: {workerId})");

                // Verify user is a Worker
                if (userType?.ToLower() != "worker")
                {
                    _logger.LogWarning($"Non-worker user attempted to access worker dashboard: {userType}");
                    TempData["ErrorMessage"] = "Access denied. Worker account required.";
                    return RedirectToAction("Index", "Home");
                }

                // Default fallback values from claims
                ViewBag.UserName = userName;
                ViewBag.UserId = workerId;
                ViewBag.UserEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "";
                ViewBag.ProfilePictureUrl = "/assets/images/default-avatar.png";
                ViewBag.UserType = userType;

                // Try to get full worker details from API
                try
                {
                    UserDetailsDto? workerDetails = await _userService.GetUserDetailsAsync(workerId);

                    if (workerDetails != null)
                    {
                        // Override ViewBag values with database details
                        ViewBag.UserFirstName = workerDetails.FirstName;
                        ViewBag.UserLastName = workerDetails.LastName;
                        ViewBag.UserUserId = workerDetails.UserId.ToString().Split('-')[0];
                        ViewBag.UserEmail = workerDetails.Email;
                        ViewBag.UserLocation = $"{workerDetails.City}, {workerDetails.StateProvince}";
                        ViewBag.ProfilePictureUrl = workerDetails.ProfilePictureUrl ?? "/assets/images/default-avatar.png";
                        ViewBag.UserPhone = workerDetails.PhoneNumber;
                        ViewBag.UserTier = workerDetails.Tier;
                        ViewBag.State = workerDetails.StateProvince ?? "Unknown";
                        ViewBag.Country = workerDetails.Country ?? "Unknown";
                        ViewBag.City = workerDetails.City ?? "Unknown";

                        _logger.LogInformation("Worker details successfully loaded from API for {WorkerId}", workerId);
                    }
                    else
                    {
                        _logger.LogWarning("Worker details not found in API for {WorkerId}", workerId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to fetch worker details from API for {WorkerId}", workerId);
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading worker dashboard");
                return View("Error");
            }
        }


        public IActionResult MyJobs()
        {
            if (!IsWorker())
                return RedirectToAction("Index", "Home");

            // TODO: Implement job listing
            return View();
        }

        public IActionResult Schedule()
        {
            if (!IsWorker())
                return RedirectToAction("Index", "Home");

            // TODO: Implement schedule view
            return View();
        }

        public IActionResult Earnings()
        {
            if (!IsWorker())
                return RedirectToAction("Index", "Home");

            // TODO: Implement earnings view
            return View();
        }

        public IActionResult Profile()
        {
            if (!IsWorker())
                return RedirectToAction("Index", "Home");

            ViewBag.UserEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            ViewBag.UserName = User.Identity?.Name;

            // TODO: Load profile from API
            return View();
        }

        #region Helper Methods

        private Guid GetCurrentUserId()
        {
            try
            {
                // Try different claim types that might contain the user ID
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? User.FindFirst("sub")?.Value
                               ?? User.FindFirst("userId")?.Value;

                if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }

                _logger.LogWarning("Unable to extract user ID from claims");
                return Guid.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting user ID from token");
                return Guid.Empty;
            }
        }

        private string? GetUserType()
        {
            // Try to get user type from different possible claim names
            return User.FindFirst("userType")?.Value
                ?? User.FindFirst(ClaimTypes.Role)?.Value
                ?? User.FindFirst("role")?.Value;
        }

        private bool IsWorker()
        {
            var userType = GetUserType();
            return userType?.ToLower() == "worker";
        }

        #endregion
    }
}