using System;

namespace CleanSync.Booking.Domain.ValueObjects
{
    /// <summary>
    /// Represents the buffer time required before and/or after a booking or job.
    /// Used to prevent scheduling overlaps and manage resource recovery/setup.
    /// </summary>
    public class BufferTime : IEquatable<BufferTime>
    {
        public TimeSpan Before { get; set; }  // Changed from { get; } to { get; set; }
        public TimeSpan After { get; set; }   // Changed from { get; } to { get; set; }

        // Parameterless constructor for EF Core
        public BufferTime() { }

        public BufferTime(TimeSpan before, TimeSpan after)
        {
            if (before < TimeSpan.Zero || after < TimeSpan.Zero)
                throw new ArgumentException("Buffer times cannot be negative.");

            Before = before;
            After = after;
        }

        /// <summary>
        /// Total buffer time (before + after).
        /// </summary>
        public TimeSpan Total => Before + After;

        public bool Equals(BufferTime? other)
        {
            return other != null && Before == other.Before && After == other.After;
        }

        public override bool Equals(object? obj) => obj is BufferTime other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Before, After);

        public override string ToString()
        {
            return $"Before: {Before.TotalMinutes} min, After: {After.TotalMinutes} min";
        }

        public static bool operator ==(BufferTime? left, BufferTime? right) =>
            left?.Equals(right) ?? right is null;
        public static bool operator !=(BufferTime? left, BufferTime? right) =>
            !(left == right);
    }
}