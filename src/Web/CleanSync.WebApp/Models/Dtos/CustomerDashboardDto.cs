public class CustomerDashboardDto
{
    public string CustomerName { get; set; }
    public string UpcomingBooking { get; set; }
    public IEnumerable<BookingHistoryDto> BookingHistory { get; set; }
    public string SubscriptionPlanType { get; set; }
    public string NextBillingDate { get; set; }
    public string Subscription { get; set; } 
}

public class BookingHistoryDto
{
    public string Date { get; set; }
    public string ServiceType { get; set; }
    public string Status { get; set; }
    public string Price { get; set; }
}
