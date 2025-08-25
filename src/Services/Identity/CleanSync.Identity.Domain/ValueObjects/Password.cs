
/// <summary>
/// Represents a user's password in a value object form.
/// This class enforces security constraints and encapsulates password validation logic
/// such as minimum length, complexity requirements, and hashing if necessary.
/// 
/// Value objects help maintain data integrity and avoid misuse of string fields by
/// enforcing business rules in a single place.
/// </summary>


using System.Text.RegularExpressions;
using CleanSync.Identity.Domain.Constants;

namespace CleanSync.Identity.Domain.ValueObjects
{
    public class Password
    {
        public string Value { get; }

        public Password(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Password cannot be empty");

            if (value.Length < ValidationConstants.MinPasswordLength || value.Length > ValidationConstants.MaxPasswordLength)
                throw new ArgumentException($"Password must be between {ValidationConstants.MinPasswordLength} and {ValidationConstants.MaxPasswordLength} characters.");

            if (!Regex.IsMatch(value, ValidationConstants.StrongPasswordRegex))
                throw new ArgumentException("Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.");

            Value = value;
        }

        public override string ToString() => Value;

        public override bool Equals(object? obj) => obj is Password other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();
    }
}
