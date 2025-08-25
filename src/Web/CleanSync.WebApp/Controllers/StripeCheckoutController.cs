using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CleanSync.WebApp.Models.Dtos;

namespace CleanSync.WebApp.Controllers
{
    public class StripeCheckoutController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public StripeCheckoutController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [HttpPost]
        public async Task<IActionResult> Create(decimal amount, string couponCode, string serviceName)
        {
            // --- BUILD THE REQUEST MODEL WITH ALL REQUIRED FIELDS ---
            var paymentRequest = new PaymentRequestModel
            {
                Amount = 1794,
                PlanId = "None",
                CouponCode = "None",
                ServiceName = serviceName ?? "One-Time Service",
                Email = "testuser@example.com"   // <-- send this
            };


            // --- PREPARE API CLIENT ---
            var client = _clientFactory.CreateClient();

            // Serialize the request
            var json = JsonConvert.SerializeObject(paymentRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // --- CALL BACKEND API DIRECTLY ---
            var apiUrl = "https://localhost:7001/api/Payments/create-checkout-session";
            var response = await client.PostAsync(apiUrl, content);

            // --- LOG STATUS AND BODY FOR DEBUGGING ---
            var responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"StatusCode: {response.StatusCode}");
            Console.WriteLine($"ResponseBody: {responseContent}");

            // --- SUCCESS CHECK ---
            if (response.IsSuccessStatusCode)
            {
                var result = JsonConvert.DeserializeObject<dynamic>(responseContent);
                var checkoutUrl = result?.url?.ToString();

                if (!string.IsNullOrEmpty(checkoutUrl))
                {
                    return Redirect(checkoutUrl); // Redirect to Stripe Checkout
                }
            }

            // --- HANDLE FAILURE ---
            TempData["Error"] = "Failed to create Stripe session.";
            return RedirectToAction("Error", "Home");
        }
    }
}
