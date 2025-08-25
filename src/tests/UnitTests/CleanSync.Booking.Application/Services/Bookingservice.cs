using System;
using System.Linq;
using System.Threading.Tasks;
using CleanSync.Booking.Application.DTOs;
using CleanSync.Booking.Domain.Entities;
using CleanSync.Booking.Domain.Enums;
using CleanSync.Booking.Domain.ValueObjects;
using CleanSync.Booking.Infrastructure.Data;
using CleanSync.Booking.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CleanSync.Booking.Tests.Services
{
    public class BookingServiceTests
    {
        private readonly BookingDbContext _dbContext;
        private readonly Mock<ILogger<BookingService>> _loggerMock;
        private readonly Mock<IPaymentService> _paymentServiceMock;
        private readonly BookingService _service;

        public BookingServiceTests()
        {
            var options = new DbContextOptionsBuilder<BookingDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // fresh DB per test
                .Options;

            _dbContext = new BookingDbContext(options);
            _loggerMock = new Mock<ILogger<BookingService>>();
            _paymentServiceMock = new Mock<IPaymentService>();

            // Default mock for payment
            _paymentServiceMock
                .Setup(p => p.ProcessAdvancePaymentAsync(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<string>()))
                .ReturnsAsync(new PaymentResult { IsSuccess = true, PaymentId = Guid.NewGuid().ToString() });

            _service = new BookingService(_dbContext, _loggerMock.Object, _paymentServiceMock.Object);
        }

        [Fact]
        public async Task CreateBookingWithFormData_ShouldCreateBooking_AndConfirmPayment()
        {
            // Arrange
            var dto = new CreateBookingDto
            {
                CustomerId = Guid.NewGuid(),
                ServiceCategory = "house",
                Complexity = "basic",
                BookingDateTime = DateTime.UtcNow.AddHours(1),
                TotalAmount = 1000m,
                Frequency = "once",
                TimeSlot = "morning",
                Notes = "test booking",
                PaymentAttempts = 0,
                AddressId = Guid.NewGuid(),
                IsFirstTimeCustomer = true
            };

            // Act
            var response = await _service.CreateBookingWithFormDataAsync(dto);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(dto.CustomerId, response.CustomerId);
            Assert.Equal(BookingStatus.Confirmed, response.Status); // because mocked payment succeeded
            Assert.Equal("INR", response.TotalPriceCurrency);
        }

        [Fact]
        public async Task GetBookingByIdAsync_ShouldReturnBooking_WhenExists()
        {
            // Arrange
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                ServiceId = Guid.NewGuid(),
                Status = BookingStatus.Pending,
                TotalPrice = new Money(500, "INR"),
                CreatedAt = DateTime.UtcNow,
                BookingTime = DateTime.UtcNow
            };
            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetBookingByIdAsync(booking.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(booking.Id, result.Id);
            Assert.Equal(BookingStatus.Pending, result.Status);
        }

        [Fact]
        public async Task UpdateBookingAsync_ShouldUpdateStatus_WhenTransitionIsValid()
        {
            // Arrange
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                ServiceId = Guid.NewGuid(),
                Status = BookingStatus.Pending,
                TotalPrice = new Money(500, "INR"),
                CreatedAt = DateTime.UtcNow,
                BookingTime = DateTime.UtcNow
            };
            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();

            var dto = new UpdateBookingDto
            {
                Status = BookingStatus.Confirmed
            };

            // Act
            var result = await _service.UpdateBookingAsync(booking.Id, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(BookingStatus.Confirmed, result.Status);
        }

        [Fact]
        public async Task UpdatePaymentStatusAsync_ShouldSetConfirmed_WhenPaymentSuccess()
        {
            // Arrange
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                ServiceId = Guid.NewGuid(),
                Status = BookingStatus.Pending,
                TotalPrice = new Money(500, "INR"),
                CreatedAt = DateTime.UtcNow,
                BookingTime = DateTime.UtcNow
            };
            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();

            var dto = new PaymentStatusUpdateDto
            {
                PaymentStatus = "success",
                AttemptNumber = 1
            };

            // Act
            var result = await _service.UpdatePaymentStatusAsync(booking.Id, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(BookingStatus.Confirmed, result.Status);
        }

        [Fact]
        public async Task DeleteBookingAsync_ShouldRemoveBooking_WhenExists()
        {
            // Arrange
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                ServiceId = Guid.NewGuid(),
                Status = BookingStatus.Pending,
                TotalPrice = new Money(500, "INR"),
                CreatedAt = DateTime.UtcNow,
                BookingTime = DateTime.UtcNow
            };
            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();

            // Act
            var deleted = await _service.DeleteBookingAsync(booking.Id);

            // Assert
            Assert.True(deleted);
            Assert.False(await _dbContext.Bookings.AnyAsync(b => b.Id == booking.Id));
        }

        [Fact]
        public async Task ConfirmBookingAsync_ShouldConfirm_WhenPaymentSucceeds()
        {
            // Arrange
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                ServiceId = Guid.NewGuid(),
                Status = BookingStatus.Pending,
                TotalPrice = new Money(500, "INR"),
                CreatedAt = DateTime.UtcNow,
                BookingTime = DateTime.UtcNow
            };
            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.ConfirmBookingAsync(booking.Id);

            // Assert
            Assert.True(result);
            var updated = await _dbContext.Bookings.FindAsync(booking.Id);
            Assert.Equal(BookingStatus.Confirmed, updated.Status);
        }
    }
}
