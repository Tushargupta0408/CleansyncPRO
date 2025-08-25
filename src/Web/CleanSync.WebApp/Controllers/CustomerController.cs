using CleanSync.WebApp.Models.BookingformDto;
using CleanSync.WebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace CleanSync.WebApp.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly BookingApiService _bookingApiService;
        private readonly PricingCalculationService _pricingService;
        private readonly PaymentApiService _paymentService;
        private readonly ILogger<CustomerController> _logger;
        private readonly UserService _userService;
        private readonly IMemoryCache _memoryCache; // Add this
        private readonly IHttpClientFactory _httpClientFactory; // Add this

        public CustomerController(
            BookingApiService bookingApiService,
            PricingCalculationService pricingService,
            PaymentApiService paymentService,
            ILogger<CustomerController> logger,
            UserService userService, 
            IMemoryCache memoryCache,
    IHttpClientFactory httpClientFactory)
        {
            _bookingApiService = bookingApiService;
            _pricingService = pricingService;
            _paymentService = paymentService;
            _logger = logger;
            _userService = userService;
            _memoryCache = memoryCache;
            _httpClientFactory = httpClientFactory;
        }


        // In CustomerController.cs - Update the Dashboard method
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var customerId = GetCurrentUserId();
                // DEBUG: Log all claims
                _logger.LogInformation("=== DEBUG: User Claims ===");
                foreach (var claim in User.Claims)
                {
                    _logger.LogInformation("Claim: {Type} = {Value}", claim.Type, claim.Value);
                }
                _logger.LogInformation("CustomerId extracted: {CustomerId}", customerId);
                _logger.LogInformation("=== END DEBUG ===");

                if (customerId == Guid.Empty)
                {
                    return RedirectToAction("Login", "Account");
                }

                if (customerId == Guid.Empty)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Try to get full user details from database
                UserDetailsDto? userDetails = null;
                try
                {
                    userDetails = await _userService.GetUserDetailsAsync(customerId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to fetch user details from API");
                }

                if (userDetails != null)
                {
                    // Use database details
                    ViewBag.UserFirstName = userDetails.FirstName;
                    ViewBag.UserUserId = userDetails.UserId.ToString().Split('-')[0];
                    ViewBag.UserLastName = userDetails.LastName;
                    ViewBag.UserEmail = userDetails.Email;
                    ViewBag.UserLocation = $"{userDetails.City}, {userDetails.StateProvince}";
                    ViewBag.ProfilePictureUrl = userDetails.ProfilePictureUrl ?? "/assets/images/default-avatar.png";
                    ViewBag.UserPhone = userDetails.PhoneNumber;
                    ViewBag.UserType = userDetails.UserType;
                    ViewBag.UserTier = userDetails.Tier;
                    ViewBag.State = userDetails.StateProvince ?? "Unknown";
                    ViewBag.Country = userDetails.Country ?? "Unknown";
                    ViewBag.city = userDetails.City ?? "Unknown";
                    ViewBag.AddressLine1 = userDetails.AddressLine1 ?? "Unknown";
                    ViewBag.AddressLine2 = userDetails.AddressLine2 ?? "Unknown";
                }
                else
                {
                    // Fallback to JWT claims if API fails
                    var fullName = User.FindFirst("unique_name")?.Value ?? "User";
                    var firstName = fullName.Split(' ').FirstOrDefault() ?? fullName;

                    ViewBag.UserFirstName = firstName;
                    ViewBag.UserFullName = fullName;
                    ViewBag.UserEmail = User.FindFirst("email")?.Value ?? "";
                    ViewBag.ProfilePictureUrl = "/assets/images/default-avatar.png";
                    ViewBag.UserType = User.FindFirst("userType")?.Value ?? "Customer";
                }

                // Get upcoming bookings
  

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                return View("Error");
            }
        }

        /// <summary>
        /// Display the multi-step booking form
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> BookingForm()
        {
            try
            {
                var customerId = GetCurrentUserId();
                if (customerId == Guid.Empty)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Initialize form with default values
                var model = new BookingFormDto
                {
                    CustomerId = customerId,
                    ServiceCategory = "",
                    Complexity = "moderate",
                    Frequency = "onetime",
                    TimeSlot = "9am",
                    IsFirstTimeCustomer = await IsFirstTimeCustomerAsync(customerId),
                    ServiceDate = DateTime.Today.AddDays(1), // Tomorrow as minimum date
                    PaymentAttempts = 0
                };

                // Load available services for dropdown
                ViewBag.AvailableServices = await _bookingApiService.GetAvailableServicesAsync();

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading booking form");
                TempData["ErrorMessage"] = "Unable to load booking form. Please try again.";
                return RedirectToAction("Dashboard");
            }
        }

        /// <summary>
        /// Handle final booking form submission (Step 5)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookingForm(BookingFormDto model)
        {
            try
            {
                var customerId = GetCurrentUserId();
                if (customerId == Guid.Empty)
                {
                    return RedirectToAction("Login", "Account");
                }

                model.CustomerId = customerId;

                if (!ModelState.IsValid)
                {
                    // Reload form data on validation error
                    ViewBag.AvailableServices = await _bookingApiService.GetAvailableServicesAsync();
                    return View(model);
                }

                // Create the booking via API
                var bookingResult = await _bookingApiService.CreateBookingAsync(model);

                if (bookingResult == null)
                {
                    ModelState.AddModelError("", "Failed to create booking. Please try again.");
                    ViewBag.AvailableServices = await _bookingApiService.GetAvailableServicesAsync();
                    return View(model);
                }

                // Store booking info in memory cache for payment callback
                var cacheKey = $"booking_payment_{bookingResult.Id}";
                _memoryCache.Set(cacheKey, new
                {
                    BookingId = bookingResult.Id,
                    CustomerId = customerId,
                    TotalAmount = bookingResult.TotalPriceAmount,
                    ServiceName = model.ServiceCategory
                }, TimeSpan.FromMinutes(30));

                // Get user details
                var userDetails = await _userService.GetUserDetailsAsync(customerId);
                var userEmail = userDetails?.Email ?? User.FindFirst(ClaimTypes.Email)?.Value ?? "";
                var userPhone = userDetails?.PhoneNumber ?? "";

                // Calculate advance amount (50%)
                var advanceAmount = (int)(bookingResult.TotalPriceAmount * 0.5m * 100); // Convert to cents for Stripe

                // Create payment request for Stripe
                var paymentRequest = new
                {
                    email = userEmail,
                    planId = bookingResult.Id.ToString(),
                    planType = 0, // One-time payment
                    couponCode = "None",
                    serviceName = GetServiceDisplayName(model.ServiceCategory),
                    amount = advanceAmount,
                    phone = userPhone
                };

                // Call Stripe checkout session API
                using var httpClient = _httpClientFactory.CreateClient();
                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(paymentRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await httpClient.PostAsync(
                    "https://localhost:7001/api/Payments/create-checkout-session",
                    jsonContent
                );

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var checkoutResponse = JsonSerializer.Deserialize<CheckoutSessionResponse>(responseContent);

                    if (!string.IsNullOrEmpty(checkoutResponse?.url))
                    {
                        // Redirect to Stripe checkout
                        return Redirect(checkoutResponse.url);
                    }
                }

                // If payment initiation fails, still show booking confirmation with warning
                _logger.LogWarning($"Failed to create Stripe checkout for booking {bookingResult.Id}");
                TempData["WarningMessage"] = "Booking created but payment initialization failed. Please complete payment from your bookings page.";
                return RedirectToAction("BookingConfirmation", new { id = bookingResult.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing booking form submission");
                ModelState.AddModelError("", "An error occurred while processing your booking. Please try again.");
                ViewBag.AvailableServices = await _bookingApiService.GetAvailableServicesAsync();
                return View(model);
            }
        }

        /// <summary>
        /// Handle successful payment callback from Stripe
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> PaymentSuccess([FromQuery] string session_id, [FromQuery] string booking_id)
        {
            try
            {
                if (string.IsNullOrEmpty(booking_id))
                {
                    TempData["ErrorMessage"] = "Invalid payment callback.";
                    return RedirectToAction("Dashboard");
                }

                // Retrieve booking info from cache
                var cacheKey = $"booking_payment_{booking_id}";
                if (_memoryCache.TryGetValue(cacheKey, out var cachedBooking))
                {
                    // Update booking payment status
                    await _bookingApiService.UpdateBookingPaymentStatusAsync(
                        Guid.Parse(booking_id),
                        "Paid",
                        session_id
                    );

                    TempData["SuccessMessage"] = "Payment successful! Your booking is confirmed.";
                    return RedirectToAction("BookingConfirmation", new { id = booking_id });
                }

                // If cache expired, still try to show booking
                return RedirectToAction("BookingConfirmation", new { id = booking_id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment success callback");
                TempData["ErrorMessage"] = "Error processing payment confirmation.";
                return RedirectToAction("Dashboard");
            }
        }

        /// <summary>
        /// Handle cancelled payment callback from Stripe
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> PaymentCancel([FromQuery] string booking_id)
        {
            try
            {
                if (!string.IsNullOrEmpty(booking_id))
                {
                    TempData["WarningMessage"] = "Payment was cancelled. You can complete payment later from your bookings.";
                    return RedirectToAction("BookingConfirmation", new { id = booking_id });
                }

                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling payment cancellation");
                return RedirectToAction("Dashboard");
            }
        }

        // Helper method to get service display name
        private string GetServiceDisplayName(string serviceCategory)
        {
            var serviceNames = new Dictionary<string, string>
    {
        { "house", "House Cleaning" },
        { "office", "Office Cleaning" },
        { "commercial", "Commercial Cleaning" },
        { "residential", "Residential Cleaning" },
        { "window", "Window Cleaning" },
        { "carpet", "Carpet Cleaning" },
        { "floor", "Floor Cleaning" },
        { "car", "Car Cleaning" }
    };

            return serviceNames.TryGetValue(serviceCategory.ToLower(), out var name)
                ? name
                : "Cleaning Service";
        }

        // Helper method to get user phone (implement based on your user service)
        private async Task<string> GetUserPhoneAsync(Guid userId)
        {
            try
            {
                var userDetails = await _userService.GetUserDetailsAsync(userId);
                return userDetails?.PhoneNumber ?? "";
            }
            catch
            {
                return "";
            }
        }

        // Response class for Stripe checkout session
        public class CheckoutSessionResponse
        {
            public string url { get; set; }
        }


        /// <summary>
        /// AJAX endpoint for real-time pricing calculation
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CalculatePrice([FromBody] PricingRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Invalid pricing request" });
                }

                // Set customer ID for loyalty calculations
                request.CustomerId = GetCurrentUserId();
                if (request.CustomerId == Guid.Empty)
                {
                    request.CustomerId = null;
                }

                // Call backend pricing API
                var pricing = await _pricingService.CalculatePricingAsync(request);

                if (pricing == null)
                {
                    return Json(new { success = false, message = "Unable to calculate pricing" });
                }

                return Json(new
                {
                    success = true,
                    data = pricing
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating price for request: {@Request}", request);
                return Json(new { success = false, message = "Pricing calculation failed" });
            }
        }

        /// <summary>
        /// AJAX endpoint to get available services
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetServices()
        {
            try
            {
                var services = await _bookingApiService.GetAvailableServicesAsync();
                return Json(new { success = true, data = services });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available services");
                return Json(new { success = false, message = "Unable to load services" });
            }
        }

        /// <summary>
        /// AJAX endpoint to get available time slots for a date
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetTimeSlots([FromBody] TimeSlotRequest request)
        {
            try
            {
                // For now, return static time slots since backend doesn't have dynamic scheduling yet
                var timeSlots = GetStaticTimeSlots();

                // TODO: When you implement dynamic scheduling in backend, call API here
                // var timeSlots = await _bookingApiService.GetAvailableTimeSlotsAsync(request.Date, request.ServiceCategory);

                return Json(new { success = true, data = timeSlots });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting time slots for date: {Date}", request.Date);
                return Json(new { success = false, message = "Unable to load time slots" });
            }
        }



        /// <summary>
        /// Display booking confirmation page
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> BookingConfirmation(Guid id)
        {
            try
            {
                var booking = await _bookingApiService.GetBookingByIdAsync(id);

                if (booking == null)
                {
                    TempData["ErrorMessage"] = "Booking not found.";
                    return RedirectToAction("Dashboard");
                }

                // Verify this booking belongs to current user
                var customerId = GetCurrentUserId();
                if (booking.CustomerId != customerId)
                {
                    TempData["ErrorMessage"] = "Access denied.";
                    return RedirectToAction("Dashboard");
                }

                return View(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading booking confirmation for ID: {BookingId}", id);
                TempData["ErrorMessage"] = "Unable to load booking details.";
                return RedirectToAction("Dashboard");
            }
        }

        /// <summary>
        /// Display user's booking history
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            try
            {
                var customerId = GetCurrentUserId();
                if (customerId == Guid.Empty)
                {
                    return RedirectToAction("Login", "Account");
                }

                // TODO: Implement GetCustomerBookingsAsync in BookingApiService
                // var bookings = await _bookingApiService.GetCustomerBookingsAsync(customerId);

                var bookings = new List<BookingResponseDto>(); // Placeholder
                return View(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading customer bookings");
                return View("Error");
            }
        }


        private Guid GetCurrentUserId()
        {
            try
            {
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

        private async Task<bool> IsFirstTimeCustomerAsync(Guid customerId)
        {
            try
            {
                // TODO: Implement this API call or add to existing service
                // For now, assume all are first-time customers
                await Task.CompletedTask;
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking first-time customer status for {CustomerId}", customerId);
                return true; // Default to first-time for safety (applies discount)
            }
        }

        private List<TimeSlotDto> GetStaticTimeSlots()
        {
            return new List<TimeSlotDto>
        {
            new() { Value = "9am", DisplayTime = "9:00 AM", IsAvailable = true, IsPremium = false },
            new() { Value = "11am", DisplayTime = "11:00 AM", IsAvailable = true, IsPremium = false },
            new() { Value = "1pm", DisplayTime = "1:00 PM", IsAvailable = false, IsPremium = false }, // Booked example
            new() { Value = "3pm", DisplayTime = "3:00 PM", IsAvailable = true, IsPremium = false },
            new() { Value = "5pm", DisplayTime = "5:00 PM", IsAvailable = true, IsPremium = true, PremiumAmount = 100 },
            new() { Value = "7pm", DisplayTime = "7:00 PM", IsAvailable = true, IsPremium = true, PremiumAmount = 100 }
        };
        }

       
    }

    // Helper classes for AJAX requests
    public class TimeSlotRequest
    {
        public DateTime Date { get; set; }
        public string ServiceCategory { get; set; } = string.Empty;
    }
}