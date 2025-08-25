using System;

namespace CleanSync.Booking.Domain.ValueObjects
{
    /// <summary>
    /// Represents a full physical address, optionally including coordinates.
    /// </summary>
    public class Address : IEquatable<Address>
    {
        public string Street { get; init; }
        public string City { get; init; }
        public string State { get; init; }
        public string PostalCode { get; init; }
        public string Country { get; init; }

        /// <summary>
        /// Optional latitude for geolocation purposes.
        /// </summary>
        public double? Latitude { get; init; }  // Changed from { get; } to { get; init; }

        /// <summary>
        /// Optional longitude for geolocation purposes.
        /// </summary>
        public double? Longitude { get; init; }  // Changed from { get; } to { get; init; }

        public Address(
            string street,
            string city,
            string state,
            string postalCode,
            string country,
            double? latitude = null,
            double? longitude = null)
        {
            Street = street ?? throw new ArgumentNullException(nameof(street));
            City = city ?? throw new ArgumentNullException(nameof(city));
            State = state ?? throw new ArgumentNullException(nameof(state));
            PostalCode = postalCode ?? throw new ArgumentNullException(nameof(postalCode));
            Country = country ?? throw new ArgumentNullException(nameof(country));
            Latitude = latitude;
            Longitude = longitude;
        }

        public override string ToString()
        {
            return $"{Street}, {City}, {State}, {PostalCode}, {Country}";
        }

        public bool Equals(Address other)
        {
            return Street == other.Street &&
                   City == other.City &&
                   State == other.State &&
                   PostalCode == other.PostalCode &&
                   Country == other.Country &&
                   Latitude == other.Latitude &&
                   Longitude == other.Longitude;
        }

        public override bool Equals(object? obj) => obj is Address other && Equals(other);
        public override int GetHashCode() =>
            HashCode.Combine(Street, City, State, PostalCode, Country, Latitude, Longitude);

        public static bool operator ==(Address left, Address right) => left.Equals(right);
        public static bool operator !=(Address left, Address right) => !left.Equals(right);
    }
}