using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using CleanSync.WebApp.Models.Dtos;

namespace CleanSync.WebApp.Controllers
{
    [Route("[controller]")]
    public class ChangePasswordController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ChangePasswordController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("ChangePasswordAsync")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordDto model)
        {
            Console.WriteLine($"📩 ChangePassword Request: Old={model.OldPassword}, New={model.NewPassword}, Confirm={model.ConfirmNewPassword}");

            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid input." });

            // 🔑 Read JWT from Authorization header instead of cookie
            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                Console.WriteLine("❌ No JWT found in Authorization header.");
                return Unauthorized(new { message = "User not authenticated." });
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();

            var client = _httpClientFactory.CreateClient("IdentityApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.PostAsJsonAsync("api/Auth/change-password", model);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ Password changed successfully!");
                    return Ok(new { message = "Password changed successfully." });
                }

                Console.WriteLine($"📡 API Response Status: {response.StatusCode}");
                Console.WriteLine($"📡 API Response Body: {await response.Content.ReadAsStringAsync()}");

                var errorMessage = await response.Content.ReadAsStringAsync();
                return BadRequest(new { message = errorMessage });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Exception in ChangePassword: {ex}");
                return StatusCode(500, new { message = $"Server error: {ex.Message}" });
            }
        }
    }
}
