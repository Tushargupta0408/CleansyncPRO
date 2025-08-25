namespace CleanSync.Payment.Domain.ValueObjects
{
    public record BillingAddress(string Street, string City, string State, string ZipCode, string Country);
}
