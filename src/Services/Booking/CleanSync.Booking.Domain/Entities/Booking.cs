using System;
using CleanSync.Booking.Domain.Enums;   
using CleanSync.Booking.Domain.ValueObjects;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a customer's booking for a service, including schedule, price, and current status.
    /// </summary>
    public class Booking
    {
        /// <summary>
        /// Primary key of the Booking entity.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// ID of the customer who made the booking.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// ID of the worker assigned to this booking. Nullable until assigned.
        /// </summary>
        public Guid? WorkerId { get; set; }
   

        /// <summary>
        /// ID of the service being booked.
        /// </summary>
        public Guid ServiceId { get; set; }

        /// <summary>
        /// ID of the schedule that defines the service timing.
        /// </summary>
        public Guid ScheduleId { get; set; }

        /// <summary>
        /// Current status of the booking (Pending, Confirmed, Completed, etc.).
        /// </summary>
        public BookingStatus Status { get; set; }

        /// <summary>
        /// Final calculated total price for the booking.
        /// </summary>
        public Money TotalPrice { get; set; }

        public Service Service { get; set; }
        public string? ServiceCategory { get; set; }
        public Schedule Schedule { get; set; }

        /// <summary>
        /// Timestamp when the booking was created by the customer.
        /// </summary>
        public DateTime BookingTime { get; set; }

        /// <summary>
        /// Scheduled start time of the service.
        /// </summary>
        public DateTime ScheduledStartTime { get; set; }

        /// <summary>
        /// Scheduled end time of the service.
        /// </summary>
        public DateTime ScheduledEndTime { get; set; }

        /// <summary>
        /// Optional buffer time before the scheduled start.
        /// </summary>
        public TimeSpan? BufferBefore { get; set; }

        /// <summary>
        /// Optional buffer time after the scheduled end.
        /// </summary>
        public TimeSpan? BufferAfter { get; set; }

        /// <summary>
        /// Indicates if the loyalty discount or points were applied.
        /// </summary>
        public bool IsLoyaltyApplied { get; set; }

        /// <summary>
        /// Reference to an enterprise contract for special pricing.
        /// </summary>
        public Guid? EnterpriseContractId { get; set; }

        /// <summary>
        /// Reference to the SLA applicable to this booking.
        /// </summary>
        public Guid? SlaId { get; set; }

        /// <summary>
        /// Reference to the applicable cancellation policy.
        /// </summary>
        public Guid? CancellationPolicyId { get; set; }

        /// <summary>
        /// Reference to the feedback given after the service.
        /// </summary>
        public Guid? FeedbackId { get; set; }

        /// <summary>
        /// Timestamp when the booking entity was created in the system.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the booking was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        // ADD these properties to your Booking entity:

        /// <summary>
        /// Service complexity level from form (basic, moderate, advanced)
        /// </summary>
        public string? Complexity { get; set; }

        /// <summary>
        /// Service frequency from form (onetime, weekly, monthly)
        /// </summary>
        public string? Frequency { get; set; }

        /// <summary>
        /// Time slot selected from form (9am, 5pm, etc.)
        /// </summary>
        public string? TimeSlot { get; set; }

        /// <summary>
        /// Customer notes from booking form
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Number of payment attempts for retry logic
        /// </summary>
        public int PaymentAttempts { get; set; } = 0;

        /// <summary>
        /// Address ID where service will be performed
        /// </summary>
        public string? AddressId { get; set; }
    }
}
