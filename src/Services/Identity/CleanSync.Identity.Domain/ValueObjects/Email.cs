using System.Text.RegularExpressions;

namespace CleanSync.Identity.Domain.ValueObjects
{
    public class Email
    {
        public string Value { get; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !Regex.IsMatch(value, @"^\S+@\S+\.\S+$"))
                throw new ArgumentException("Invalid email format");

            Value = value;
        }

        public override string ToString() => Value;

        public override bool Equals(object? obj) =>
            obj is Email other && Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);

        public override int GetHashCode() => Value.GetHashCode();
    }
}
