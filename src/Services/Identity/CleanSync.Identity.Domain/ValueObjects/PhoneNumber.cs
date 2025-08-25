/// <summary>
/// Represents a validated phone number in a value object format.
/// It ensures the phone number is properly formatted and meets required standards (e.g., E.164).
/// 
/// Value objects protect against invalid data entry by validating rules before persistence,
/// avoiding raw string usage throughout the application.
/// </summary>


using System.Text.RegularExpressions;
using CleanSync.Identity.Domain.Constants;
namespace CleanSync.Identity.Domain.ValueObjects
{
    public class PhoneNumber
    {
        public string Value { get; }

        public PhoneNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Phone number cannot be empty");

            if (!Regex.IsMatch(value, ValidationConstants.PhoneNumberRegex))
                throw new ArgumentException("Invalid phone number format");

            Value = value;
        }

        public override string ToString() => Value;

        public override bool Equals(object? obj) => obj is PhoneNumber other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();
    }
}
