using System;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Feedback submitted by a customer or worker after a booking.
    /// </summary>
    public class BookingFeedback
    {
        /// <summary>
        /// Unique identifier for the feedback entry.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The ID of the related booking.
        /// </summary>
        public Guid BookingId { get; set; }

        /// <summary>
        /// ID of the user (customer or worker) who submitted the feedback.
        /// </summary>
        public Guid SubmittedByUserId { get; set; }

        /// <summary>
        /// Indicates whether the feedback was given by a customer (true) or a worker (false).
        /// </summary>
        public bool IsFromCustomer { get; set; }

        /// <summary>
        /// Star rating from 1 to 5.
        /// </summary>
        public int Rating { get; set; }

        /// <summary>
        /// Optional free-text comment about the booking.
        /// </summary>
        public string? Comment { get; set; }

        /// <summary>
        /// Timestamp when the feedback was submitted.
        /// </summary>
        public DateTime SubmittedAt { get; set; }
    }
}
