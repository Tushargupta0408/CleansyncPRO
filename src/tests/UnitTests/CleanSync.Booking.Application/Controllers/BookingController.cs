using CleanSync.Booking.API.Controllers;
using CleanSync.Booking.Application.DTOs;
using CleanSync.Booking.Application.Interface;
using CleanSync.Booking.Application.Interfaces;
using CleanSync.Booking.Domain.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;
using Xunit;

namespace CleanSync.Booking.API.Tests.Controllers
{
    public class BookingControllerTests
    {
        private readonly Mock<IBookingService> _mockBookingService;
        private readonly Mock<IPricingService> _mockPricingService;
        private readonly Mock<ILogger<BookingController>> _mockLogger;
        private readonly BookingController _controller;
        private readonly Guid _testUserId = Guid.NewGuid();
        private readonly Guid _testBookingId = Guid.NewGuid();

        public BookingControllerTests()
        {
            _mockBookingService = new Mock<IBookingService>();
            _mockPricingService = new Mock<IPricingService>();
            _mockLogger = new Mock<ILogger<BookingController>>();
            _controller = new BookingController(
                _mockBookingService.Object,
                _mockPricingService.Object,
                _mockLogger.Object);
        }

        #region CreateBooking Tests

        [Fact]
        public async Task CreateBooking_WithValidData_ReturnsCreatedResult()
        {
            // Arrange
            var createDto = new CreateBookingDto
            {
                ServiceId = Guid.NewGuid(),
                BookingDate = DateTime.UtcNow.AddDays(1),
                Notes = "Test booking"
            };

            var expectedResponse = new BookingResponseDto
            {
                Id = _testBookingId,
                CustomerId = _testUserId,
                ServiceId = createDto.ServiceId,
                BookingDate = createDto.BookingDate,
                Notes = createDto.Notes,
                Status = BookingStatus.Pending
            };

            SetupUserClaims(_testUserId);
            _mockBookingService.Setup(x => x.CreateBookingAsync(It.IsAny<CreateBookingDto>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CreateBooking(createDto);

            // Assert
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result.Result as CreatedAtActionResult;
            createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
            createdResult.Value.Should().BeEquivalentTo(expectedResponse);
            createdResult.ActionName.Should().Be(nameof(BookingController.GetBooking));
        }

        [Fact]
        public async Task CreateBooking_WithUnauthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var createDto = new CreateBookingDto();
            SetupUserClaims(Guid.Empty);

            // Act
            var result = await _controller.CreateBooking(createDto);

            // Assert
            result.Result.Should().BeOfType<UnauthorizedObjectResult>();
            var unauthorizedResult = result.Result as UnauthorizedObjectResult;
            unauthorizedResult.Value.Should().BeEquivalentTo(new { error = "Customer authentication required" });
        }

        [Fact]
        public async Task CreateBooking_WithInvalidModelState_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new CreateBookingDto();
            _controller.ModelState.AddModelError("ServiceId", "ServiceId is required");
            SetupUserClaims(_testUserId);

            // Act
            var result = await _controller.CreateBooking(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task CreateBooking_WhenServiceThrowsArgumentException_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new CreateBookingDto();
            SetupUserClaims(_testUserId);
            _mockBookingService.Setup(x => x.CreateBookingAsync(It.IsAny<CreateBookingDto>()))
                .ThrowsAsync(new ArgumentException("Invalid booking data"));

            // Act
            var result = await _controller.CreateBooking(createDto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Value.Should().BeEquivalentTo(new { error = "Invalid booking data" });
        }

        [Fact]
        public async Task CreateBooking_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var createDto = new CreateBookingDto();
            SetupUserClaims(_testUserId);
            _mockBookingService.Setup(x => x.CreateBookingAsync(It.IsAny<CreateBookingDto>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.CreateBooking(createDto);

            // Assert
            result.Result.Should().BeOfType<ObjectResult>();
            var objectResult = result.Result as ObjectResult;
            objectResult.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        }

        #endregion

        #region CalculatePrice Tests

        [Fact]
        public async Task CalculatePrice_WithValidData_ReturnsOk()
        {
            // Arrange
            var pricingRequest = new PricingRequestDto
            {
                ServiceId = Guid.NewGuid(),
                SquareMeters = 100,
                NumberOfRooms = 3
            };

            var expectedPricing = new PricingResultDto
            {
                BasePrice = 100,
                TotalPrice = 120,
                Discount = 0,
                Tax = 20
            };

            SetupUserClaims(_testUserId);
            _mockPricingService.Setup(x => x.CalculateDetailedPricingAsync(It.IsAny<PricingRequestDto>()))
                .ReturnsAsync(expectedPricing);

            // Act
            var result = await _controller.CalculatePrice(pricingRequest);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            okResult.Value.Should().BeEquivalentTo(expectedPricing);
        }

        [Fact]
        public async Task CalculatePrice_WithNoAuthenticatedUser_StillCalculatesPrice()
        {
            // Arrange
            var pricingRequest = new PricingRequestDto();
            var expectedPricing = new PricingResultDto { TotalPrice = 100 };

            SetupUserClaims(Guid.Empty);
            _mockPricingService.Setup(x => x.CalculateDetailedPricingAsync(It.IsAny<PricingRequestDto>()))
                .ReturnsAsync(expectedPricing);

            // Act
            var result = await _controller.CalculatePrice(pricingRequest);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            _mockPricingService.Verify(x => x.CalculateDetailedPricingAsync(
                It.Is<PricingRequestDto>(p => p.CustomerId == null)), Times.Once);
        }

   