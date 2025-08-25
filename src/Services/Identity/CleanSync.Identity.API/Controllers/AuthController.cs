using Ardalis.Result;
using BCrypt.Net;
using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.DTOs.Response;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Domain.Enums;
using CleanSync.Identity.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CleanSync.Identity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IdentityDbContext _context;
        private readonly TokenService _jwtService;
        private readonly IAuthService _authService;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly OtpService _otpService;
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;

        public AuthController(


            IdentityDbContext context,
            TokenService jwtService,
            IAuthService authService,
            IPasswordHasher<User> passwordHasher,
            OtpService otpService, 
            SignInManager<User> signInManager, 
            UserManager<User> userManager) // Injected OtpService
        {
            _context = context;
            _jwtService = jwtService;
            _authService = authService;
            _passwordHasher = passwordHasher;
            _otpService = otpService;
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            Console.WriteLine("[AuthController] Login called");

            try
            {
                var user = await _context.Users
                    .Include(u => u.CustomerProfile)
                    .Include(u => u.WorkerProfile)
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (user == null)
                {
                    Console.WriteLine("[AuthController] User not found");
                    return Unauthorized(new { message = "Invalid credentials" });
                }

                var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

                if (verificationResult == PasswordVerificationResult.Failed)
                {
                    Console.WriteLine("[AuthController] Password verification failed");
                    return Unauthorized(new { message = "Invalid credentials" });
                }
                if (user.UserType == UserType.Admin)
                {
                    var token = _jwtService.GenerateTokenForAdmin(user);
                    return Ok(new TokenResponseDto
                    {
                        AccessToken = token,
                        ExpiresIn = 3600,
                        UserName = $"{user.FirstName} {user.LastName}",
                        UserType = "Admin"
                    });
                }

                // ✅ Send OTP to email after successful password verification
                _otpService.GenerateAndSendOtp(user.Email);
                Console.WriteLine("[AuthController] OTP sent");

                return Ok(new { message = "OTP sent to your email. Please verify." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthController] Exception in Login: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerifyDto request)
        {
            var user = await _context.Users
                .Include(u => u.CustomerProfile)
                .Include(u => u.WorkerProfile)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                return Unauthorized(new { message = "Invalid user." });

            bool isOtpValid = _otpService.ValidateOtp(request.Email, request.OtpCode);
            if (!isOtpValid)
                return Unauthorized(new { message = "Invalid or expired OTP." });

            // ✅ Generate token based on user type
            if (user.CustomerProfile != null)
            {
                var token = _jwtService.GenerateTokenForCustomer(user.CustomerProfile);
                return Ok(new TokenResponseDto
                {
                    AccessToken = token,
                    ExpiresIn = 3600,
                    UserName = $"{user.CustomerProfile.FirstName} {user.CustomerProfile.LastName}",
                    UserType = "Customer" // ✅ Add this
                });
            }
            else if (user.WorkerProfile != null)
            {
                var token = _jwtService.GenerateTokenForWorker(user.WorkerProfile);
                return Ok(new TokenResponseDto
                {
                    AccessToken = token,
                    ExpiresIn = 3600,
                    UserName = $"{user.WorkerProfile.FirstName} {user.WorkerProfile.LastName}",
                    UserType = "Worker" // ✅ Add this
                });
            }

            return Unauthorized(new { message = "No associated profile found." });
        }

        [HttpPost("register/customer")]
        public async Task<IActionResult> RegisterCustomer([FromBody] CustomerRegisterDto dto)
        {
            Console.WriteLine("[AuthController] RegisterCustomer called");
            try
            {
                Console.WriteLine("📦 DTO Data: " + JsonSerializer.Serialize(dto));
                var token = await _authService.RegisterCustomerAsync(dto);
                Console.WriteLine("[AuthController] RegisterCustomer success");
                return Ok(token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthController] Exception in RegisterCustomer: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("register/worker")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RegisterWorker([FromForm] WorkerRegisterDto dto)
        {
            Console.WriteLine("[AuthController] RegisterWorker called");
            try
            {
                Console.WriteLine($"Received file: {dto.GovernmentId?.FileName}");

                if (dto.GovernmentId != null)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var filePath = Path.Combine(uploadsFolder, dto.GovernmentId.FileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.GovernmentId.CopyToAsync(stream);
                    }

                    Console.WriteLine($"✅ File saved: {filePath}");
                }

                var token = await _authService.RegisterWorkerAsync(dto);
                Console.WriteLine("[AuthController] RegisterWorker success");
                return Ok(token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthController] Exception in RegisterWorker: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }

        [HttpGet("email-exists")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckEmailExists([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest(new { message = "Email is required." });

            var userExists = await _context.Users.AnyAsync(u => u.Email == email);
            return Ok(new { exists = userExists });
        }

        [HttpGet("phone-exists")]
        public async Task<IActionResult> PhoneExists([FromQuery] string phone)
        {
            var exists = await _context.Users.AnyAsync(u => u.PhoneNumber == phone);
            return Ok(new { exists });
        }


        [HttpGet("google-login")]
        public IActionResult ExternalLogin(
            [FromQuery] string provider,
            [FromQuery] string returnUrl = "/",
            [FromQuery] string userType = "Customer")
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Auth", new { returnUrl, userType });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet("external-login-callback")]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = "/", string userType = "Customer")
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return BadRequest(new { message = "External login failed." });

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var firstName = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? "Google";
            var lastName = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? "User";

            var existingUser = await _userManager.Users
                .Include(u => u.CustomerProfile)
                .Include(u => u.WorkerProfile)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (existingUser != null)
            {
                // ✅ Enforce role-matching rule
                if (userType == "Customer" && existingUser.WorkerProfile != null)
                {
                    return BadRequest(new
                    {
                        message = "This Google account is already registered as a Worker. You cannot log in as a Customer."
                    });
                }
                else if (userType == "Worker" && existingUser.CustomerProfile != null)
                {
                    return BadRequest(new
                    {
                        message = "This Google account is already registered as a Customer. You cannot log in as a Worker."
                    });
                }

                var loginResult = await _signInManager.ExternalLoginSignInAsync(
                    info.LoginProvider,
                    info.ProviderKey,
                    isPersistent: false
                );

                if (!loginResult.Succeeded)
                {
                    await _userManager.AddLoginAsync(existingUser, info);
                }
            }
            else
            {
                // Create new user with selected role
                var newUser = new User
                {
                    Id = Guid.NewGuid(),
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    EmailConfirmed = true,
                    UserType = userType == "Worker" ? UserType.Worker : UserType.Customer
                };

                var result = await _userManager.CreateAsync(newUser);
                if (!result.Succeeded)
                    return BadRequest(new { message = "Failed to create user." });

                await _userManager.AddLoginAsync(newUser, info);

                if (userType == "Worker")
                {
                    var worker = new Worker
                    {
                        Id = Guid.NewGuid(),
                        UserId = newUser.Id,
                        Email = email,
                        FirstName = firstName,
                        LastName = lastName,
                        Status = WorkerStatus.PendingApproval
                    };
                    _context.Workers.Add(worker);
                }
                else
                {
                    var customer = new Customer
                    {
                        Id = Guid.NewGuid(),
                        UserId = newUser.Id,
                        Email = email,
                        FirstName = firstName,
                        LastName = lastName
                    };
                    _context.Customers.Add(customer);
                }

                await _context.SaveChangesAsync();
            }

            // Reload user with profile
            var userWithProfile = await _userManager.Users
                .Include(u => u.CustomerProfile)
                .Include(u => u.WorkerProfile)
                .FirstOrDefaultAsync(u => u.Email == email);

            // Generate token based on profile
            string token = null;
            string role = null;

            if (userWithProfile.CustomerProfile != null)
            {
                token = _jwtService.GenerateTokenForCustomer(userWithProfile.CustomerProfile);
                role = "Customer";
            }
            else if (userWithProfile.WorkerProfile != null)
            {
                token = _jwtService.GenerateTokenForWorker(userWithProfile.WorkerProfile);
                role = "Worker";
            }
            else
            {
                return Unauthorized(new { message = "No associated profile found." });
            }

            // ✅ Redirect to frontend
            return Redirect($"https://localhost:5101/auth/external-callback?token={token}&role={role}");
        }



        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            Console.WriteLine("=== 🔑 ChangePassword API Endpoint Hit ===");
            Console.WriteLine($"OldPassword: {model.OldPassword}");
            Console.WriteLine($"NewPassword: {model.NewPassword}");
            Console.WriteLine($"ConfirmNewPassword: {model.ConfirmNewPassword}");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState invalid.");
                foreach (var kv in ModelState)
                {
                    foreach (var err in kv.Value.Errors)
                    {
                        Console.WriteLine($"   - {kv.Key}: {err.ErrorMessage}");
                    }
                }
                return BadRequest(new { message = "Invalid input." });
            }

            // 🔐 Extract user ID from JWT claims
            var userId = User?.FindFirst("sub")?.Value
                      ?? User?.FindFirst("id")?.Value
                      ?? User?.FindFirst("userId")?.Value;

            Console.WriteLine($"👤 UserId from JWT: {userId}");

            if (string.IsNullOrEmpty(userId))
            {
                Console.WriteLine("❌ No userId found in JWT claims.");
                return Unauthorized(new { message = "User not authenticated." });
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                Console.WriteLine($"❌ User not found for ID {userId}");
                return Unauthorized(new { message = "User not found." });
            }

            Console.WriteLine($"✅ User found: {user.Email}");

            // 🔐 Attempt password change
            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                Console.WriteLine("❌ ChangePassword failed:");
                foreach (var err in errors)
                {
                    Console.WriteLine($"   - {err}");
                }
                return BadRequest(new { message = string.Join("; ", errors) });
            }

            Console.WriteLine("✅ Password changed successfully.");
            return Ok(new { message = "Password changed successfully." });
        }






    }
}
