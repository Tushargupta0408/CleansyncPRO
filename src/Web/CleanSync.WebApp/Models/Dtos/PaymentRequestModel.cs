namespace CleanSync.WebApp.Models.Dtos
{
    public class PaymentRequestModel
    {
        public decimal? Amount { get; set; }
        public string PlanId { get; set; }        // optional for subscriptions
        public string CouponCode { get; set; }    // optional
        public string ServiceName { get; set; }
        public string Email { get; set; }


    }
}
