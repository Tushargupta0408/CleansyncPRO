using CleanSync.Booking.Domain.Enums;
using CleanSync.Booking.Domain.ValueObjects;
using System;
using System.Net;
using System.Security.AccessControl;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents the availability of a specific resource (e.g., vehicle, tool, team)
    /// needed to fulfill one or more bookings.
    /// </summary>
    public class ResourceInventory
    {
        /// <summary>
        /// Unique identifier for the resource inventory entry.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Type of resource being tracked (e.g., Equipment, Vehicle, Team).
        /// </summary>
        public Enums.ResourceType ResourceType { get; set; }

        /// <summary>
        /// Descriptive name for the resource.
        /// </summary>
        public string ResourceName { get; set; } = string.Empty;

        /// <summary>
        /// Maximum quantity of this resource that can be used across bookings.
        /// </summary>
        public int TotalQuantity { get; set; }

        /// <summary>
        /// Quantity currently available for booking in the given timeslot.
        /// </summary>
        public int AvailableQuantity { get; set; }

        /// <summary>
        /// The time window during which this resource is available.
        /// </summary>
      

        /// <summary>
        /// Optional location information if the resource is fixed to a site.
 

        // Individual TimeSlot properties
        public DateTime TimeSlotStart { get; set; }
        public DateTime TimeSlotEnd { get; set; }

        // Individual Address properties (if needed)
        public string? LocationStreet { get; set; }
        public string? LocationCity { get; set; }
        public string? LocationState { get; set; }
        public string? LocationPostalCode { get; set; }
        public string? LocationCountry { get; set; }


    }
}
