using System;
using System.Threading.Tasks;
using CleanSync.Payment.Domain.Entities;
using CleanSync.Payment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanSync.Payment.Application.Services
{
    public class PaymentCustomerService
    {
        private readonly PaymentDbContext _context;

        public PaymentCustomerService(PaymentDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // ✅ Get existing PaymentCustomer by StripeCustomerId
        public async Task<PaymentCustomer?> GetByStripeCustomerIdAsync(string stripeCustomerId)
        {
            if (string.IsNullOrWhiteSpace(stripeCustomerId))
                return null;

            return await _context.PaymentCustomers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.StripeCustomerId == stripeCustomerId);
        }

        // ✅ Create a new PaymentCustomer safely
        public async Task<PaymentCustomer> CreateAsync(
            Guid userId,
            string stripeCustomerId,
            string email,
            string billingName = "N/A",
            string billingAddressLine1 = "N/A",
            string billingAddressLine2 = "",
            string city = "N/A",
            string country = "N/A",
            string postalCode = "000000",
            string phone = "0000000000" // ✅ Default non-null phone
        )
        {
            if (string.IsNullOrWhiteSpace(stripeCustomerId))
                throw new ArgumentException("Stripe customer ID is required.", nameof(stripeCustomerId));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.", nameof(email));

            var customer = new PaymentCustomer
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                StripeCustomerId = stripeCustomerId,
                Email = email,
                BillingName = billingName,
                BillingAddressLine1 = billingAddressLine1,
                BillingAddressLine2 = billingAddressLine2,
                City = city,
                Country = country,
                PostalCode = postalCode,
                Phone = phone, // ✅ Prevent NULL in DB
                CreatedAt = DateTime.UtcNow
            };

            _context.PaymentCustomers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        // ✅ Get existing or create new PaymentCustomer
        public async Task<PaymentCustomer> CreateOrGetAsync(
            string stripeCustomerId,
            string userIdString,
            string email,
            string billingName = "N/A",
            string billingAddressLine1 = "N/A",
            string billingAddressLine2 = "",
            string city = "N/A",
            string country = "N/A",
            string postalCode = "000000",
            string phone = "0000000000" // ✅ Pass phone to CreateAsync
        )
        {
            var existing = await GetByStripeCustomerIdAsync(stripeCustomerId);
            if (existing != null) return existing;

            if (!Guid.TryParse(userIdString, out var userId))
                userId = Guid.NewGuid();

            return await CreateAsync(
                userId,
                stripeCustomerId,
                email,
                billingName,
                billingAddressLine1,
                billingAddressLine2,
                city,
                country,
                postalCode,
                phone
            );
        }
    }
}
