using CleanSync.Payment.API.Models;
using CleanSync.Payment.Application.DTO;
using CleanSync.Payment.Application.Services;
using CleanSync.Payment.Domain.Entities;
using CleanSync.Payment.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using DomainSubscription = CleanSync.Payment.Domain.Entities.Subscription;

namespace CleanSync.Payment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Apply authorization to all endpoints by default
    public class PaymentsController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly Subs _subscriptionService;
        private readonly PaymentCustomerService _customerService;
        private readonly SessionService _sessionService;
        private readonly PromotionCodeService _promoService;
        private readonly CustomerService _stripeCustomerService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(
            IConfiguration config,
            Subs subscriptionService,
            PaymentCustomerService customerService,
            SessionService sessionService,
            PromotionCodeService promoService,
            IHttpClientFactory httpClientFactory,
            ILogger<PaymentsController> logger)
        {
            _config = config;
            _subscriptionService = subscriptionService;
            _customerService = customerService;
            _sessionService = sessionService;
            _promoService = promoService;
            _stripeCustomerService = new CustomerService();
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpPost("create-checkout-session")]
        public async Task<IActionResult> CreateCheckoutSession([FromBody] CreateSessionDto dto)
        {
            try
            {
                // Use the same pattern as BookingController
                var authenticatedUserId = GetAuthenticatedUserId();

                if (authenticatedUserId == Guid.Empty)
                {
                    return Unauthorized(new { error = "Customer authentication required" });
                }

                // Get user email and name from claims
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value
                            ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value;

                var userName = User.FindFirst(ClaimTypes.Name)?.Value
                            ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;

                if (string.IsNullOrEmpty(userEmail))
                {
                    return BadRequest(new { error = "User email not found in token" });
                }

                _logger.LogInformation("Creating checkout session for user: {UserId}, Email: {Email}",
                    authenticatedUserId, userEmail);

                var phone = dto.Phone ?? "0000000000";
                var amountToCharge = dto.Amount;

                // Create or get Stripe Customer
                var stripeCustomer = await _stripeCustomerService.CreateAsync(new CustomerCreateOptions
                {
                    Email = userEmail,
                    Phone = phone,
                    Name = userName,
                    Metadata = new Dictionary<string, string>
                    {
                        { "user_id", authenticatedUserId.ToString() },
                        { "user_name", userName ?? "" }
                    }
                });

                // Ensure PaymentCustomer in DB
                await _customerService.CreateOrGetAsync(
                    stripeCustomer.Id,
                    authenticatedUserId.ToString(),
                    userEmail,
                    billingName: userName ?? "N/A",
                    billingAddressLine1: dto.BillingAddress ?? "N/A",
                    billingAddressLine2: "",
                    city: dto.City ?? "N/A",
                    country: dto.Country ?? "India",
                    postalCode: dto.PostalCode ?? "000000",
                    phone: phone
                );

                // Create checkout session with booking metadata
                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    Customer = stripeCustomer.Id,
                    SuccessUrl = $"{_config["Stripe:SuccessUrl"]}?session_id={{CHECKOUT_SESSION_ID}}&booking_id={dto.BookingId}",
                    CancelUrl = $"{_config["Stripe:CancelUrl"]}?booking_id={dto.BookingId}",
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                Currency = "inr",
                                UnitAmount = (long)(amountToCharge * 100),
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = dto.ServiceName ?? "Cleaning Service",
                                    Description = $"{dto.ServiceCategory} - {dto.Complexity} - {dto.Frequency}"
                                },
                            },
                            Quantity = 1
                        }
                    },
                    Mode = "payment",
                    Metadata = new Dictionary<string, string>
                    {
                        { "user_id", authenticatedUserId.ToString() },
                        { "booking_id", dto.BookingId ?? "" },
                        { "service_category", dto.ServiceCategory ?? "" },
                        { "complexity", dto.Complexity ?? "" },
                        { "frequency", dto.Frequency ?? "" },
                        { "time_slot", dto.TimeSlot ?? "" },
                        { "booking_date", dto.BookingDateTime?.ToString("yyyy-MM-dd HH:mm") ?? "" },
                        { "total_amount", dto.TotalAmount?.ToString() ?? amountToCharge.ToString() },
                        { "service_name", dto.ServiceName ?? "" }
                    },
                    AutomaticTax = new SessionAutomaticTaxOptions { Enabled = false }
                };

                var session = await _sessionService.CreateAsync(options);

                _logger.LogInformation("Checkout session created successfully: {SessionId} for booking: {BookingId}",
                    session.Id, dto.BookingId);

                return Ok(new
                {
                    url = session.Url,
                    sessionId = session.Id
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating checkout session");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while creating the checkout session." });
            }
        }

        // Helper method to get authenticated user ID (same pattern as BookingController)
        private Guid GetAuthenticatedUserId()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value
                               ?? User.FindFirst("sub")?.Value
                               ?? User.FindFirst("userId")?.Value;

                if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }

                return Guid.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting user ID from token");
                return Guid.Empty;
            }
        }

        //[HttpPost("webhook")]
        //[AllowAnonymous] // Webhooks come from Stripe, not authenticated users
        //public async Task<IActionResult> StripeWebhook()
        //{
        //    var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        //    var secret = _config["Stripe:WebhookSecret"];

        //    try
        //    {
        //        var stripeEvent = EventUtility.ConstructEvent(json, Request.Headers["Stripe-Signature"], secret);

        //        try
        //        {
        //            switch (stripeEvent.Type)
        //            {
        //                case "checkout.session.completed":
        //                    {
        //                        var session = stripeEvent.Data.Object as Session;
        //                        if (session != null && session.PaymentStatus == "paid")
        //                        {
        //                            // Extract booking metadata
        //                            var bookingId = session.Metadata.ContainsKey("booking_id") ? session.Metadata["booking_id"] : null;

        //                            if (!string.IsNullOrEmpty(bookingId))
        //                            {
        //                                // Update booking status in Booking API
        //                                await UpdateBookingStatusAsync(bookingId, "success", session.Id, session.PaymentIntentId);
        //                            }

        //                            // Save payment record
        //                            var sub = await MapFromCheckoutSessionAsync(session);
        //                            if (sub != null)
        //                                await _subscriptionService.CreateOrUpdateAsync(sub);
        //                        }
        //                        break;
        //                    }

        //                case "payment_intent.payment_failed":
        //                    {
        //                        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
        //                        if (paymentIntent != null && paymentIntent.Metadata.ContainsKey("booking_id"))
        //                        {
        //                            var bookingId = paymentIntent.Metadata["booking_id"];
        //                            await UpdateBookingStatusAsync(bookingId, "failed", "", paymentIntent.Id);
        //                        }
        //                        break;
        //                    }

        //                default:
        //                    break;
        //            }
        //        }
        //        catch (Exception innerEx)
        //        {
        //            _logger.LogError(innerEx, "Error processing event {EventType}", stripeEvent.Type);
        //        }

        //        return Ok();
        //    }
        //    catch (StripeException e)
        //    {
        //        _logger.LogError(e, "Stripe signature verification failed");
        //        return BadRequest(new { error = e.Message });
        //    }
        //}

        private async Task UpdateBookingStatusAsync(string bookingId, string paymentStatus, string sessionId, string paymentIntentId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                // Create internal service token for API-to-API communication
                var serviceToken = GenerateServiceToken();
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", serviceToken);

                var updateRequest = new
                {
                    paymentStatus = paymentStatus == "success" ? "Success" : "Failed",
                    paymentId = sessionId,
                    transactionId = paymentIntentId,
                    attemptNumber = 1,
                    paidAmount = 0m, // Will be updated from session data
                    failureReason = paymentStatus == "failed" ? "Payment failed at Stripe" : ""
                };

                var json = JsonConvert.SerializeObject(updateRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync(
                    $"{_config["Services:BookingApi"]}/api/booking/{bookingId}/payment-status",
                    content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to update booking status: {Error}", error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating booking status");
            }
        }

        private string GenerateServiceToken()
        {
            // Generate a service-to-service JWT token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
    issuer: _config["Jwt:Issuer"],
    audience: _config["Jwt:Issuer"],
    claims: new[]
    {
                    new Claim("service", "PaymentAPI"),
                    new Claim("purpose", "booking-update"),
                    new Claim(ClaimTypes.NameIdentifier, "payment-service"),
                    new Claim(ClaimTypes.Role, "Service")
    },
    expires: DateTime.UtcNow.AddMinutes(5),
    signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Updated mapping methods...
        private async Task<DomainSubscription> MapFromCheckoutSessionAsync(Session session)
        {
            if (session == null) return null;

            var metadata = session.Metadata ?? new Dictionary<string, string>();
            metadata.TryGetValue("user_id", out string userId);
            metadata.TryGetValue("booking_id", out string bookingId);
            metadata.TryGetValue("service_name", out string serviceName);
            metadata.TryGetValue("total_amount", out string totalAmountStr);
            metadata.TryGetValue("advance_amount", out string advanceAmountStr);

            decimal.TryParse(advanceAmountStr ?? session.AmountTotal?.ToString() ?? "0", out decimal amount);
            amount = amount / 100; // Convert from cents to rupees

            var stripeCustomerId = session.CustomerId;
            var email = session.CustomerDetails?.Email ?? "unknown@example.com";
            var phone = session.CustomerDetails?.Phone ?? "0000000000";

            if (string.IsNullOrWhiteSpace(stripeCustomerId))
            {
                _logger.LogWarning("Stripe Customer ID missing in checkout session event.");
                return null;
            }

            var paymentCustomer = await _customerService.CreateOrGetAsync(
                stripeCustomerId,
                userId ?? Guid.NewGuid().ToString(),
                email,
                billingName: session.CustomerDetails?.Name ?? "N/A",
                billingAddressLine1: session.CustomerDetails?.Address?.Line1 ?? "N/A",
                billingAddressLine2: session.CustomerDetails?.Address?.Line2 ?? "",
                city: session.CustomerDetails?.Address?.City ?? "N/A",
                country: session.CustomerDetails?.Address?.Country ?? "N/A",
                postalCode: session.CustomerDetails?.Address?.PostalCode ?? "000000",
                phone: phone
            );

            return new DomainSubscription
            {
                StripeSubscriptionId = session.SubscriptionId ?? $"ONETIME_{bookingId}",
                StripeCustomerId = stripeCustomerId,
                PaymentCustomerId = paymentCustomer.Id,
                UserId = userId ?? "N/A",
                PlanId = "ONETIME",
                ServiceName = serviceName ?? "One-Time Cleaning Service",
                Amount = amount,
                StartDate = DateTime.UtcNow,
                EndDate = null,
                Status = SubscriptionStatus.Active
            };
        }

        /// <summary>
        /// Get payment status for a booking
        /// </summary>
        [HttpGet("booking/{bookingId}/status")]
        public async Task<IActionResult> GetPaymentStatus(string bookingId)
        {
            try
            {
                var authenticatedUserId = GetAuthenticatedUserId();
                if (authenticatedUserId == Guid.Empty)
                {
                    return Unauthorized(new { error = "Authentication required" });
                }

                // Here you would fetch the payment status from your database
                // This is a placeholder implementation
                return Ok(new
                {
                    bookingId = bookingId,
                    paymentStatus = "Pending",
                    lastAttempt = DateTime.UtcNow,
                    attempts = 0,
                    canRetry = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment status for booking: {BookingId}", bookingId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while retrieving payment status." });
            }
        }


        /// <summary>
        /// Get payment history for authenticated user
        /// </summary>
        [HttpGet("history")]
        public async Task<IActionResult> GetPaymentHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var authenticatedUserId = GetAuthenticatedUserId();
                if (authenticatedUserId == Guid.Empty)
                {
                    return Unauthorized(new { error = "Authentication required" });
                }

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                // Fetch payment history from your database
                // This is a placeholder - implement actual data retrieval
                var payments = new List<object>
                {
                    new
                    {
                        id = Guid.NewGuid(),
                        bookingId = "sample-booking-id",
                        amount = 500.00m,
                        status = "Success",
                        paymentDate = DateTime.UtcNow.AddDays(-7),
                        serviceName = "Basic House Cleaning"
                    }
                };

                return Ok(new
                {
                    data = payments,
                    page = page,
                    pageSize = pageSize,
                    totalCount = payments.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment history");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while retrieving payment history." });
            }
        }
    }

}