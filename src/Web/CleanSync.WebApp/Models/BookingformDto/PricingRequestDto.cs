namespace CleanSync.WebApp.Models.BookingformDto
{
    public class PricingRequestDto
    {

        public Guid? CustomerId { get; set; }
        public string ServiceCategory { get; set; } = string.Empty;
        public string Complexity { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string TimeSlot { get; set; } = string.Empty;
        public bool IsFirstTimeCustomer { get; set; } = true;
        public DateTime? BookingDate { get; set; }
        public int Rooms { get; set; } = 1;
        public int Bathrooms { get; set; } = 1;
        public int SquareFootage { get; set; } = 0;
        public bool PetFriendlyRequired { get; set; } = false;
    }
}
