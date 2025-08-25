using CleanSync.Booking.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CleanSync.Booking.Application.DTOs
{
    public class NewUpdateBookingDto
    {
        public Guid? WorkerId { get; set; }
        public BookingStatus? Status { get; set; } = (BookingStatus)2;
    }
}