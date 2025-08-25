namespace CleanSync.Payment.Domain.ValueObjects
{
	public record CardDetails(string MaskedNumber, string ExpiryMonth, string ExpiryYear, string CardholderName);
}
