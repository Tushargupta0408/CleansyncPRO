using AutoMapper;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using CleanSync.WebApp.Controllers;
using CleanSync.WebApp.Models.Dtos;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BackendDto = CleanSync.Identity.Application.DTOs.Request;
using WebDto = CleanSync.WebApp.Models.Dtos;



namespace CleanSync.WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IMapper _mapper;
        private readonly ILogger<AccountController> _logger;



        public AccountController(IHttpClientFactory httpClientFactory, IMapper mapper, ILogger<AccountController> logger )
        {
            _httpClient = httpClientFactory.CreateClient("CleanSyncApi");
            _mapper = mapper;
            _logger = logger;
       
        }

        // ===================== LOGIN =====================

        [HttpGet]
        public IActionResult Login() => View();


        // ================================
        // LOGIN - STEP 1: Email + Password
        // ================================
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            _logger.LogInformation("🚀 Login called with email: {Email}", model.Email);

            var content = new StringContent(
                JsonSerializer.Serialize(model),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("https://localhost:5001/api/Auth/login", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("📬 Login API Response Status: {StatusCode}", response.StatusCode);
            _logger.LogInformation("📦 Login API Response Body: {ResponseBody}", responseBody);

            if (response.IsSuccessStatusCode)
            {
                // Save email for OTP step
                TempData["Email"] = model.Email;

                // Just return the Login view again – frontend JS will reveal OTP box
                return Content(responseBody, "application/json");
            }

            return BadRequest(new
            {
                success = false,
                message = "Invalid email or password."
            });
        }

        // =====================================
        // OTP VERIFICATION - STEP 2: Verify OTP
        // =====================================
        [HttpPost]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerifyDto model)
        {
            _logger.LogInformation("🔐 Verifying OTP for email: {Email} | OTP: {Otp}", model.Email, model.OtpCode);

            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(model),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync("https://localhost:5001/api/Auth/verify-otp", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("📬 OTP API Response Status: {StatusCode}", response.StatusCode);
                _logger.LogInformation("📦 OTP API Response Body: {ResponseBody}", responseBody);

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<TokenResponseDto>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (result == null || string.IsNullOrEmpty(result.AccessToken))
                    {
                        _logger.LogWarning("❌ Token parsing failed.");
                        return BadRequest(new { message = "Failed to parse token from response." });
                    }

                    _logger.LogInformation("✅ Token received. User: {UserName}, Role: {Role}", result.UserName, result.UserType);


                    // 🔹 FIXED: Use property names that match your JavaScript
                    return Json(new
                    {
                        accessToken = result.AccessToken,    // ✅ Changed from "token"
                        userName = result.UserName,
                        userType = result.UserType,          // ✅ Changed from "role"
                        expiresIn = 3600
                        
                    });
                }

                // If failed, return raw error message
                _logger.LogWarning("❌ OTP verification failed. Returning raw response.");
                return BadRequest(new { message = responseBody ?? "OTP verification failed." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Exception in OTP verification.");
                return StatusCode(500, new { message = "Server error: " + ex.Message });
            }
        }




        // ===================== CUSTOMER REGISTER =====================

        [HttpGet]
        public IActionResult Register() => View();



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(WebDto.CustomerRegisterDto model)
        {

            //     foreach (var entry in ModelState)
            //     {
            //         if (entry.Value.Errors.Any())
            //         {
            //             System.Diagnostics.Debug.WriteLine($"❌ Field: {entry.Key}, Error: {entry.Value.Errors.First().ErrorMessage}");
            //         }
            //     }
            // return View(model);

            var dto = _mapper.Map<BackendDto.CustomerRegisterDto>(model);

            var response = await _httpClient.PostAsJsonAsync("https://localhost:5001/api/Auth/register/customer", dto);
            var responseContent = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine("🔍 API Response: " + responseContent);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Customer registered successfully!";
                return RedirectToAction("Login", "Account");
            }


            ModelState.AddModelError(string.Empty, $"❌ Customer registration failed: {responseContent}");
            System.Diagnostics.Debug.WriteLine(responseContent); // Or use a logger or watch
            return View("Register", model);
        }



        // ===================== WORKER REGISTER =====================

        [HttpGet]
        public IActionResult RegisterWorker() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterWorker(WebDto.WorkerRegisterDto model)
        {
            try
            {
                Console.WriteLine("[AccountController] RegisterWorker called");
                Console.WriteLine("[AccountController] Model data:");
                Console.WriteLine(JsonSerializer.Serialize(model, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                }));

                var formContent = new MultipartFormDataContent();

                // Add all string fields with validation
                if (!string.IsNullOrEmpty(model.FirstName))
                    formContent.Add(new StringContent(model.FirstName), "FirstName");
                if (!string.IsNullOrEmpty(model.LastName))
                    formContent.Add(new StringContent(model.LastName), "LastName");
                if (!string.IsNullOrEmpty(model.Email))
                    formContent.Add(new StringContent(model.Email), "Email");
                if (!string.IsNullOrEmpty(model.PhoneNumber))
                    formContent.Add(new StringContent(model.PhoneNumber), "PhoneNumber");
                if (!string.IsNullOrEmpty(model.Skills))
                    formContent.Add(new StringContent(model.Skills), "Skills");
                if (!string.IsNullOrEmpty(model.AddressLine1))
                    formContent.Add(new StringContent(model.AddressLine1), "AddressLine1");

                if (!string.IsNullOrEmpty(model.AddressLine2))
                    formContent.Add(new StringContent(model.AddressLine2), "AddressLine2");

                if (!string.IsNullOrEmpty(model.StateProvince))
                    formContent.Add(new StringContent(model.StateProvince), "StateProvince");

                if (!string.IsNullOrEmpty(model.City))
                    formContent.Add(new StringContent(model.City), "City");
                if (!string.IsNullOrEmpty(model.PostalCode))
                    formContent.Add(new StringContent(model.PostalCode), "PostalCode");
                if (!string.IsNullOrEmpty(model.Country))
                    formContent.Add(new StringContent(model.Country), "Country");
                if (!string.IsNullOrEmpty(model.Password))
                    formContent.Add(new StringContent(model.Password), "Password");
                if (!string.IsNullOrEmpty(model.ConfirmPassword))
                    formContent.Add(new StringContent(model.ConfirmPassword), "ConfirmPassword");

                formContent.Add(new StringContent(model.YearsOfExperience.ToString()), "YearsOfExperience");
                formContent.Add(new StringContent(model.TermsAccepted.ToString()), "TermsAccepted");

                if (model.DateOfBirth.HasValue)
                {
                    formContent.Add(new StringContent(model.DateOfBirth.Value.ToString("o")), "DateOfBirth");
                }

                // Handle the file
                if (model.GovernmentId != null && model.GovernmentId.Length > 0)
                {
                    Console.WriteLine($"[AccountController] Adding file: {model.GovernmentId.FileName}, Length: {model.GovernmentId.Length}");
                    var fileContent = new StreamContent(model.GovernmentId.OpenReadStream());
                    formContent.Add(fileContent, "GovernmentId", model.GovernmentId.FileName);
                }

                Console.WriteLine("[AccountController] Sending request to API");
                var response = await _httpClient.PostAsync("api/Auth/register/worker", formContent);
                var responseContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[AccountController] API Response: {response.StatusCode}");
                Console.WriteLine($"[AccountController] Response Content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Worker registration successful!";
                    return RedirectToAction("Login", "Account");
                }

                ModelState.AddModelError("", $"Worker registration failed: {responseContent}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AccountController] Exception: {ex.Message}");
                Console.WriteLine($"[AccountController] Stack trace: {ex.StackTrace}");
                ModelState.AddModelError("", "Error during registration: " + ex.Message);
            }

            return View(model);
        }




        // ===================== LOGOUT =====================

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Clear token and temp data
            return RedirectToAction("Login", "Account");
        }


        public IActionResult ExternalCallback()
        {
            return View(); // returns Views/Auth/ExternalCallback.cshtml
        }






    }
}
