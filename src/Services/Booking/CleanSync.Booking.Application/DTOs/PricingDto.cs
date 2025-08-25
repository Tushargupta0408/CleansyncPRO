using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanSync.Booking.Application.DTOs
{
    /// <summary>
    /// Contains all inputs needed to calculate dynamic pricing for a service booking.
    /// </summary>
    public class PricingContext
    {
        public Guid CustomerId { get; set; }
        public Guid ServiceId { get; set; }
        public DateTime BookingTime { get; set; }
        public string LocationZipCode { get; set; }
        public string PromoCode { get; set; }
        public bool IsEnterpriseCustomer { get; set; }
    }
}