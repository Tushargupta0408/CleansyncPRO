using System;

namespace CleanSync.Booking.Domain.ValueObjects
{
    public class Money : IEquatable<Money>
    {
        public decimal Amount { get; set; }  // Changed from private set to public set
        public string Currency { get; set; } = "USD";  // Changed from private set to public set

        // Parameterless constructor for EF Core
        public Money() { }

        public Money(decimal amount, string currency)
        {
            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency must be a valid ISO code", nameof(currency));
            Amount = amount;
            Currency = currency.ToUpperInvariant();
        }

        public Money Add(Money other)
        {
            if (Currency != other.Currency) throw new InvalidOperationException("Different currency");
            return new Money(Amount + other.Amount, Currency);
        }

        public Money Subtract(Money other)
        {
            if (Currency != other.Currency) throw new InvalidOperationException("Different currency");
            return new Money(Amount - other.Amount, Currency);
        }

        public override string ToString() => $"{Currency} {Amount:N2}";

        public override bool Equals(object? obj) => obj is Money m && Equals(m);
        public bool Equals(Money? other) => other != null && Amount == other.Amount && Currency == other.Currency;
        public override int GetHashCode() => HashCode.Combine(Amount, Currency);
        public static bool operator ==(Money? left, Money? right) => Equals(left, right);
        public static bool operator !=(Money? left, Money? right) => !Equals(left, right);
    }
}