using System;
using System.Threading.Tasks;
using CleanSync.Payment.Domain.Entities;
using CleanSync.Payment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanSync.Payment.Application.Services
{
    public class Subs
    {
        private readonly PaymentDbContext _context;

        public Subs(PaymentDbContext context)
        {
            _context = context;
        }

        //  Create or update Subscription
        public async Task CreateOrUpdateAsync(Subscription sub)
        {
            var existing = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.StripeSubscriptionId == sub.StripeSubscriptionId);

            if (existing == null)
            {
                _context.Subscriptions.Add(sub);
            }
            else
            {
                existing.Status = sub.Status;
                existing.StartDate = sub.StartDate;
                existing.EndDate = sub.EndDate;
                existing.PlanId = sub.PlanId;
                existing.ServiceName = sub.ServiceName;
                existing.Amount = sub.Amount;
                existing.PaymentCustomerId = sub.PaymentCustomerId;
                existing.StripeSubscriptionId = sub.StripeSubscriptionId;
                existing.UserId = sub.UserId;
            }

            await _context.SaveChangesAsync();
        }

        // 2️⃣ Delete Subscription
        public async Task DeleteAsync(string stripeSubscriptionId)
        {
            var sub = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSubscriptionId);

            if (sub != null)
            {
                _context.Subscriptions.Remove(sub);
                await _context.SaveChangesAsync();
            }
        }

        // 3️⃣ Get PaymentCustomer by StripeCustomerId
        public async Task<PaymentCustomer> GetPaymentCustomerByStripeIdAsync(string stripeCustomerId)
        {
            return await _context.PaymentCustomers
                .FirstOrDefaultAsync(c => c.StripeCustomerId == stripeCustomerId);
        }

        // 4️⃣ Create a new PaymentCustomer
        public async Task CreatePaymentCustomerAsync(PaymentCustomer customer)
        {
            _context.PaymentCustomers.Add(customer);
            await _context.SaveChangesAsync();
        }
    }
}
