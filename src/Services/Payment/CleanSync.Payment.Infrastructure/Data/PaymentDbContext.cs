using CleanSync.Payment.Domain.Entities;
using CleanSync.Payment.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CleanSync.Payment.Infrastructure.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
            : base(options)
        {
        }

        // Entities
        public DbSet<PaymentCustomer> PaymentCustomers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Refund> Refunds { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<TaxDetail> TaxDetails { get; set; }
        public DbSet<BillingCycle> BillingCycles { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Chargeback> Chargebacks { get; set; }
        public DbSet<AuditPaymentLog> AuditPaymentLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Enum conversions
            modelBuilder
                .ApplyEnumStringConversion<Transaction, TransactionStatus>(t => t.Status)
                .ApplyEnumStringConversion<Subscription, SubscriptionStatus>(s => s.Status)
                .ApplyEnumStringConversion<Subscription, BillingInterval>(s => s.BillingInterval)
                .ApplyEnumStringConversion<Transaction, CurrencyCode>(t => t.CurrencyCode)
                .ApplyEnumStringConversion<Subscription, CurrencyCode>(s => s.CurrencyCode)
                .ApplyEnumStringConversion<Invoice, CurrencyCode>(i => i.CurrencyCode)
                .ApplyEnumStringConversion<Refund, CurrencyCode>(r => r.CurrencyCode)
                .ApplyEnumStringConversion<PaymentMethod, PaymentMethodType>(pm => pm.MethodType)
                .ApplyEnumStringConversion<Refund, RefundReason>(r => r.Reason)
                .ApplyEnumStringConversion<Chargeback, ChargebackReason>(c => c.Reason);

            // Decimal precision
            modelBuilder.Entity<Subscription>()
                .Property(s => s.Amount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Invoice>()
                .Property(i => i.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Refund>()
                .Property(r => r.Amount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<TaxDetail>()
                .Property(td => td.TaxAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<TaxDetail>()
                .Property(td => td.TaxRate)
                .HasColumnType("decimal(5,2)");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            // Subscription string columns nullable
            modelBuilder.Entity<Subscription>()
                .Property(s => s.PlanId)
                .HasMaxLength(100)
                .IsRequired(false);

            modelBuilder.Entity<Subscription>()
                .Property(s => s.ServiceName)
                .HasMaxLength(200)
                .IsRequired(false);

            modelBuilder.Entity<Subscription>()
                .Property(s => s.StripeCustomerId)
                .HasMaxLength(100)
                .IsRequired(false);

            modelBuilder.Entity<Subscription>()
                .Property(s => s.UserId)
                .HasMaxLength(100)
                .IsRequired(false);

            // Relationships
            modelBuilder.Entity<PaymentCustomer>()
                .HasMany<Subscription>()
                .WithOne(s => s.PaymentCustomer)
                .HasForeignKey(s => s.PaymentCustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Subscription>()
                .HasMany(s => s.Transactions)
                .WithOne(t => t.Subscription)
                .HasForeignKey(t => t.SubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Subscription>()
                .HasMany(s => s.BillingCycles)
                .WithOne(bc => bc.Subscription)
                .HasForeignKey(bc => bc.SubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Transaction>()
                .HasMany<Refund>()
                .WithOne(r => r.Transaction)
                .HasForeignKey(r => r.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.PaymentMethod)
                .WithMany()
                .HasForeignKey(t => t.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne<Chargeback>()
                .WithOne(c => c.Transaction)
                .HasForeignKey<Chargeback>(c => c.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Invoice>()
                .HasMany<TaxDetail>()
                .WithOne(td => td.Invoice)
                .HasForeignKey(td => td.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Invoice>()
                .HasOne(s => s.Subscription)
                .WithMany()
                .HasForeignKey(i => i.SubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Currency PK
            modelBuilder.Entity<Currency>()
                .HasKey(c => c.Code);
        }
    }

    public static class ModelBuilderExtensions
    {
        public static ModelBuilder ApplyEnumStringConversion<TEntity, TEnum>(
            this ModelBuilder builder,
            System.Linq.Expressions.Expression<System.Func<TEntity, TEnum>> propertyExpression)
            where TEntity : class
            where TEnum : struct, System.Enum
        {
            builder.Entity<TEntity>()
                .Property(propertyExpression)
                .HasConversion<string>();
            return builder;
        }
    }
}
