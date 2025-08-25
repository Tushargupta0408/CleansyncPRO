using System;

namespace CleanSync.Booking.Domain.ValueObjects
{
    /// <summary>
    /// Represents a time window with a start and end DateTime.
    /// Immutable value object used for bookings, availability, and scheduling.
    /// </summary>
    public class TimeSlot : IEquatable<TimeSlot>
    {
        /// <summary>
        /// Start of the time slot (UTC recommended).
        /// </summary>
        public DateTime Start { get; set; }  // Changed from { get; } to { get; set; }

        /// <summary>
        /// End of the time slot (UTC recommended).
        /// </summary>
        public DateTime End { get; set; }    // Changed from { get; } to { get; set; }

        /// <summary>
        /// Total duration of the time slot.
        /// </summary>
        public TimeSpan Duration => End - Start;

        // Parameterless constructor for EF Core
        public TimeSlot() { }

        /// <summary>
        /// Creates a new <see cref="TimeSlot"/> ensuring end time is after start.
        /// </summary>
        public TimeSlot(DateTime start, DateTime end)
        {
            if (end <= start)
                throw new ArgumentException("End time must be after start time.", nameof(end));

            Start = start;
            End = end;
        }

        /// <summary>
        /// Checks if this time slot overlaps another.
        /// </summary>
        public bool Overlaps(TimeSlot other) =>
            Start < other.End && End > other.Start;

        /// <summary>
        /// Checks if a specific time is within this slot.
        /// </summary>
        public bool Contains(DateTime time) =>
            time >= Start && time <= End;

        public override string ToString() => $"{Start:u} - {End:u}";

        public bool Equals(TimeSlot? other) =>
            other != null && Start == other.Start && End == other.End;

        public override bool Equals(object? obj) =>
            obj is TimeSlot other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Start, End);

        public static bool operator ==(TimeSlot? left, TimeSlot? right) =>
            left?.Equals(right) ?? right is null;
        public static bool operator !=(TimeSlot? left, TimeSlot? right) =>
            !(left == right);
    }
}