public class PricingContext
{
    public Guid CustomerId { get; set; }
    public Guid ServiceId { get; set; }
    public DateTime BookingTime { get; set; }
    public string LocationZipCode { get; set; }
    public int LoyaltyPoints { get; set; }
    public bool IsEnterpriseCustomer { get; set; }
}
