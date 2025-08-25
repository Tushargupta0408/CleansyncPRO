namespace CleanSync.WebApp.Services
{
    public class ServiceMappingService
    {
        public ServiceInfo GetServiceInfo(string category, string complexity)
        {
            var services = new Dictionary<(string, string), ServiceInfo>
            {
                // House Cleaning
                {("house", "basic"), new ServiceInfo { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Basic House Cleaning", BasePrice = 800, Duration = TimeSpan.FromHours(1.5) }},
                {("house", "moderate"), new ServiceInfo { Id = Guid.Parse("11111111-1111-1111-1111-111111111112"), Name = "Standard House Cleaning", BasePrice = 1500, Duration = TimeSpan.FromHours(3) }},
                {("house", "advanced"), new ServiceInfo { Id = Guid.Parse("11111111-1111-1111-1111-111111111113"), Name = "Deep House Cleaning", BasePrice = 2500, Duration = TimeSpan.FromHours(5) }},
                
                // Office Cleaning
                {("office", "basic"), new ServiceInfo { Id = Guid.Parse("22222222-2222-2222-2222-222222222221"), Name = "Basic Office Cleaning", BasePrice = 1000, Duration = TimeSpan.FromHours(2) }},
                {("office", "moderate"), new ServiceInfo { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Standard Office Cleaning", BasePrice = 1800, Duration = TimeSpan.FromHours(3.5) }},
                {("office", "advanced"), new ServiceInfo { Id = Guid.Parse("22222222-2222-2222-2222-222222222223"), Name = "Deep Office Cleaning", BasePrice = 3000, Duration = TimeSpan.FromHours(6) }},
                
                // Commercial Cleaning
                {("commercial", "basic"), new ServiceInfo { Id = Guid.Parse("33333333-3333-3333-3333-333333333331"), Name = "Basic Commercial Cleaning", BasePrice = 1200, Duration = TimeSpan.FromHours(2.5) }},
                {("commercial", "moderate"), new ServiceInfo { Id = Guid.Parse("33333333-3333-3333-3333-333333333332"), Name = "Standard Commercial Cleaning", BasePrice = 2000, Duration = TimeSpan.FromHours(4) }},
                {("commercial", "advanced"), new ServiceInfo { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Deep Commercial Cleaning", BasePrice = 3200, Duration = TimeSpan.FromHours(6.5) }},
                
                // Add more combinations...
            };

            return services.GetValueOrDefault((category, complexity),
                new ServiceInfo { Id = Guid.Empty, Name = "Unknown Service", BasePrice = 1000, Duration = TimeSpan.FromHours(2) });
        }

        public TimeSlotInfo GetTimeSlotInfo(string timeSlot)
        {
            var timeSlots = new Dictionary<string, TimeSlotInfo>
            {
                {"9am", new TimeSlotInfo { StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0), Premium = 0 }},
                {"11am", new TimeSlotInfo { StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(13, 0, 0), Premium = 0 }},
                {"1pm", new TimeSlotInfo { StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(15, 0, 0), Premium = 0 }},
                {"3pm", new TimeSlotInfo { StartTime = new TimeSpan(15, 0, 0), EndTime = new TimeSpan(17, 0, 0), Premium = 0 }},
                {"5pm", new TimeSlotInfo { StartTime = new TimeSpan(17, 0, 0), EndTime = new TimeSpan(19, 0, 0), Premium = 100 }},
                {"7pm", new TimeSlotInfo { StartTime = new TimeSpan(19, 0, 0), EndTime = new TimeSpan(21, 0, 0), Premium = 100 }}
            };

            return timeSlots.GetValueOrDefault(timeSlot,
                new TimeSlotInfo { StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0), Premium = 0 });
        }

        public decimal GetFrequencyDiscount(string frequency, decimal basePrice)
        {
            return frequency switch
            {
                "weekly" => basePrice * 0.15m,   // 15% discount
                "monthly" => basePrice * 0.10m,  // 10% discount
                _ => 0m                           // No discount for one-time
            };
        }
    }

    public class ServiceInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public TimeSpan Duration { get; set; }
    }

    public class TimeSlotInfo
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal Premium { get; set; }
    }
}