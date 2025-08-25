using CleanSync.Booking.Application.DTOs;
using CleanSync.Booking.Application.Interface;
using CleanSync.Booking.Application.Interfaces;
using CleanSync.Booking.Domain.Enums;
using CleanSync.Booking.Domain.ValueObjects;
using CleanSync.Booking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CleanSync.Booking.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private static readonly TimeZoneInfo IndianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        private readonly BookingDbContext _context;
        private readonly ILogger<BookingService> _logger;
        private readonly IPaymentService _paymentService;

        public BookingService(BookingDbContext context, ILogger<BookingService> logger, IPaymentService paymentService)
        {
            _context = context;
            _logger = logger;
            _paymentService = paymentService;
        }

        // ===== TIME ZONE HELPER METHODS =====
        private DateTime GetIndianStandardTime()
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, IndianTimeZone);
        }

        private DateTime ConvertTimeSlotToIST(DateTime date, string timeSlot)
        {
            // Parse the time slot
            var hour = timeSlot.ToLower() switch
            {
                "9am" => 9,
                "11am" => 11,
                "1pm" => 13,
                "3pm" => 15,
                "5pm" => 17,
                "7pm" => 19,
                _ => 9 // default to 9am
            };

            // Create DateTime with the selected date and parsed time
            var istDateTime = new DateTime(date.Year, date.Month, date.Day, hour, 0, 0, DateTimeKind.Unspecified);

            return istDateTime;
        }

        // Create

        // ===== EXISTING METHODS =====

        public async Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto createBookingDto)
        {
            try
            {
                // Since DTO structure changed to form-based, always use the form method
                if (!string.IsNullOrEmpty(createBookingDto.ServiceCategory))
                {
                    return await CreateBookingWithFormDataAsync(createBookingDto);
                }

                // If for some reason ServiceCategory is empty, throw error
                throw new ArgumentException("ServiceCategory is required in CreateBookingDto");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking");
                throw;
            }
        }

        public async Task<BookingResponseDto?> GetBookingByIdAsync(Guid id)
        {
            try
            {
                var booking = await _context.Bookings
                    .Include(b => b.Service)
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (booking == null)
                    return null;

                return MapToResponseDto(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving booking with ID: {BookingId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<BookingListDto>> GetAllBookingsAsync(int page = 1, int pageSize = 10)
        {
            try
            {
                var bookings = await _context.Bookings
                    .Include(b => b.Service)
                    .OrderByDescending(b => b.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return bookings.Select(MapToResponseDto).Select(dto => new BookingListDto
                {
                    Id = dto.Id,
                    CustomerId = dto.CustomerId,
                    WorkerId = dto.WorkerId.HasValue ? dto.WorkerId.Value : Guid.Empty,
                    ServiceName = dto.ServiceName,
                    Status = dto.Status,
                    TotalPriceAmount = dto.TotalPriceAmount,
                    TotalPriceCurrency = dto.TotalPriceCurrency,
                    ScheduledStartTime = dto.ScheduledStartTime,
                    ScheduledEndTime = dto.ScheduledEndTime,
                    CreatedAt = dto.CreatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving bookings");
                throw;
            }
        }

        public async Task<IEnumerable<BookingListDto>> GetBookingsByCustomerIdAsync(Guid customerId)
        {
            try
            {
                var bookings = await _context.Bookings
                    .Include(b => b.Service)
                    .Where(b => b.CustomerId == customerId)
                    .OrderByDescending(b => b.CreatedAt)
                    .ToListAsync();

                return bookings.Select(MapToResponseDto).Select(dto => new BookingListDto
                {
                    Id = dto.Id,
                    CustomerId = dto.CustomerId,
                    WorkerId = dto.WorkerId.HasValue ? dto.WorkerId.Value : Guid.Empty,
                    ServiceName = dto.ServiceName,
                    Status = dto.Status,
                    TotalPriceAmount = dto.TotalPriceAmount,
                    TotalPriceCurrency = dto.TotalPriceCurrency,
                    ScheduledStartTime = dto.ScheduledStartTime,
                    ScheduledEndTime = dto.ScheduledEndTime,
                    CreatedAt = dto.CreatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving bookings for customer: {CustomerId}", customerId);
                throw;
            }
        }

        public async Task<BookingResponseDto?> UpdateBookingAsync(Guid id, UpdateBookingDto updateBookingDto)
        {
            try
            {
                // First, check if booking exists
                var exists = await _context.Bookings.AnyAsync(b => b.Id == id);
                if (!exists)
                {
                    _logger.LogWarning("Booking not found: {BookingId}", id);
                    return null;
                }

                // Get the booking without tracking to validate status
                var currentBooking = await _context.Bookings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == id);

                // Validate status transition if status is being updated
                if (updateBookingDto.Status.HasValue && currentBooking != null)
                {
                    if (!IsValidStatusTransition(currentBooking.Status, updateBookingDto.Status.Value))
                    {
                        throw new InvalidOperationException($"Invalid status transition from {currentBooking.Status} to {updateBookingDto.Status.Value}");
                    }
                }

                // Build dynamic update query
                var parameters = new List<object>();
                var setClauses = new List<string>();
                var paramIndex = 0;

                if (updateBookingDto.WorkerId.HasValue)
                {
                    setClauses.Add($"WorkerId = @p{paramIndex}");
                    parameters.Add(updateBookingDto.WorkerId.Value);
                    paramIndex++;
                }

                if (updateBookingDto.Status.HasValue)
                {
                    setClauses.Add($"Status = @p{paramIndex}");
                    parameters.Add(updateBookingDto.Status.Value.ToString());
                    paramIndex++;
                }

                if (updateBookingDto.ScheduledStartTime.HasValue)
                {
                    setClauses.Add($"ScheduledStartTime = @p{paramIndex}");
                    parameters.Add(updateBookingDto.ScheduledStartTime.Value);
                    paramIndex++;
                }

                if (updateBookingDto.ScheduledEndTime.HasValue)
                {
                    setClauses.Add($"ScheduledEndTime = @p{paramIndex}");
                    parameters.Add(updateBookingDto.ScheduledEndTime.Value);
                    paramIndex++;
                }

                // Always update UpdatedAt with IST
                setClauses.Add($"UpdatedAt = @p{paramIndex}");
                parameters.Add(GetIndianStandardTime());
                paramIndex++;

                // Add the ID parameter
                parameters.Add(id);

                if (setClauses.Count == 1) // Only UpdatedAt
                {
                    _logger.LogWarning("No fields to update for booking: {BookingId}", id);
                    return await GetBookingByIdAsync(id);
                }

                // Execute raw SQL update
                var sql = $"UPDATE Bookings SET {string.Join(", ", setClauses)} WHERE Id = @p{paramIndex}";
                var rowsAffected = await _context.Database.ExecuteSqlRawAsync(sql, parameters.ToArray());

                _logger.LogInformation("Updated {RowsAffected} rows for booking {BookingId}", rowsAffected, id);

                // Fetch and return the updated booking
                return await GetBookingByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating booking: {BookingId}", id);
                throw;
            }
        }

        // Helper method for status validation - STRICT VERSION
        private bool IsValidStatusTransition(BookingStatus currentStatus, BookingStatus newStatus)
        {
            // Define valid status transitions
            var validTransitions = new Dictionary<BookingStatus, List<BookingStatus>>
            {
                [BookingStatus.Pending] = new List<BookingStatus>
                {
                    BookingStatus.Confirmed,     // Can only go to Confirmed or Cancelled from Pending
                    BookingStatus.Cancelled
                },
                [BookingStatus.Confirmed] = new List<BookingStatus>
                {
                    BookingStatus.InProgress,    // Can only go to InProgress or Cancelled from Confirmed
                    BookingStatus.Cancelled
                },
                [BookingStatus.InProgress] = new List<BookingStatus>
                {
                    BookingStatus.Completed,     // Can only go to Completed or Failed from InProgress
                    BookingStatus.Failed
                },
                [BookingStatus.Completed] = new List<BookingStatus>(),  // No transitions from Completed
                [BookingStatus.Cancelled] = new List<BookingStatus>(),  // No transitions from Cancelled
                [BookingStatus.Failed] = new List<BookingStatus>()      // No transitions from Failed
            };

            // Check if transition is valid
            if (validTransitions.ContainsKey(currentStatus))
            {
                return validTransitions[currentStatus].Contains(newStatus);
            }

            return false;
        }

        public async Task<bool> DeleteBookingAsync(Guid id)
        {
            try
            {
                var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
                if (booking == null)
                    return false;

                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Booking deleted successfully: {BookingId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting booking: {BookingId}", id);
                throw;
            }
        }

        public async Task<bool> BookingExistsAsync(Guid id)
        {
            try
            {
                return await _context.Bookings.AnyAsync(b => b.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking booking existence: {BookingId}", id);
                throw;
            }
        }

        // ===== NEW METHODS =====

        public async Task<BookingResponseDto?> UpdatePaymentStatusAsync(Guid bookingId, PaymentStatusUpdateDto request)
        {
            try
            {
                var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId);
                if (booking == null)
                    return null;

                // Update payment status based on payment result
                switch (request.PaymentStatus.ToLower())
                {
                    case "success":
                        booking.Status = Domain.Enums.BookingStatus.Confirmed;
                        _logger.LogInformation("Payment successful for booking {BookingId}, status updated to Confirmed", bookingId);
                        break;

                    case "failed":
                        // Keep as Pending for retry, or Cancel if max attempts exceeded
                        if (request.AttemptNumber >= 4)
                        {
                            booking.Status = Domain.Enums.BookingStatus.Cancelled;
                            _logger.LogWarning("Payment failed for booking {BookingId} after {Attempts} attempts, booking cancelled",
                                bookingId, request.AttemptNumber);
                        }
                        else
                        {
                            booking.Status = Domain.Enums.BookingStatus.Pending;
                            _logger.LogInformation("Payment failed for booking {BookingId}, attempt {Attempt}, keeping as Pending",
                                bookingId, request.AttemptNumber);
                        }
                        break;

                    case "pending":
                        booking.Status = Domain.Enums.BookingStatus.Pending;
                        break;

                    default:
                        throw new ArgumentException($"Invalid payment status: {request.PaymentStatus}");
                }

                booking.UpdatedAt = GetIndianStandardTime();
                await _context.SaveChangesAsync();

                _logger.LogInformation("Payment status updated for booking {BookingId}: {Status}",
                    bookingId, request.PaymentStatus);

                return await GetBookingByIdAsync(bookingId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment status for booking: {BookingId}", bookingId);
                throw;
            }
        }

        public async Task<IEnumerable<ServiceDto>> GetAvailableServicesAsync()
        {
            try
            {
                var services = await _context.Services
                    .Where(s => !string.IsNullOrEmpty(s.Name))
                    .ToListAsync();

                if (!services.Any())
                {
                    // Return default services based on your pricing table if no services in database
                    return GetDefaultServices();
                }

                return services.Select(s => new ServiceDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    BasePrice = s.BasePrice.Amount,
                    Currency = s.BasePrice.Currency,
                    EstimatedDuration = s.EstimatedDuration,
                    IsActive = true,
                    Category = GetServiceCategory(s.Name)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available services");
                throw;
            }
        }

        public async Task<BookingResponseDto> CreateBookingWithFormDataAsync(CreateBookingDto createBookingDto)
        {
            try
            {
                _logger.LogInformation("Starting booking creation for customer: {CustomerId}", createBookingDto.CustomerId);

                // Map service category to service ID
                var serviceId = await MapServiceCategoryToIdAsync(createBookingDto.ServiceCategory, createBookingDto.Complexity);
                _logger.LogInformation("Service mapped to ID: {ServiceId}", serviceId);

                // Parse the booking date properly
                DateTime bookingDate;
                if (!string.IsNullOrEmpty(createBookingDto.SelectedDate))
                {
                    // Use the selected date if provided
                    bookingDate = DateTime.Parse(createBookingDto.SelectedDate);
                }
                else
                {
                    // Fallback to BookingDateTime
                    bookingDate = createBookingDto.BookingDateTime;
                }

                // Convert the booking date and time slot to proper IST DateTime
                var scheduledStartTime = ConvertTimeSlotToIST(bookingDate, createBookingDto.TimeSlot);


                // Calculate duration based on service type
                var duration = GetServiceDuration(createBookingDto.ServiceCategory, createBookingDto.Complexity);
                var scheduledEndTime = scheduledStartTime.Add(duration);


                // Get current IST time for booking creation
                var currentISTTime = GetIndianStandardTime();

                // Create booking entity with ALL form data mapped
                var booking = new Domain.Entities.Booking
                {
                    Id = Guid.NewGuid(),
                    CustomerId = createBookingDto.CustomerId,
                    ServiceId = serviceId,
                    ScheduleId = Guid.NewGuid(),
                    Status = Domain.Enums.BookingStatus.Pending,
                    TotalPrice = new Money(createBookingDto.TotalAmount, "INR"),
                    BookingTime = currentISTTime,  // Use IST instead of UTC
                    ScheduledStartTime = scheduledStartTime,  // Properly converted IST time
                    ScheduledEndTime = scheduledEndTime,      // Properly calculated end time
                    IsLoyaltyApplied = !createBookingDto.IsFirstTimeCustomer,
                    CreatedAt = currentISTTime,  // Use IST instead of UTC

                    // Map all form fields
                    ServiceCategory = createBookingDto.ServiceCategory,
                    Complexity = createBookingDto.Complexity,
                    Frequency = createBookingDto.Frequency,
                    TimeSlot = createBookingDto.TimeSlot,
                    Notes = createBookingDto.Notes,
                    PaymentAttempts = createBookingDto.PaymentAttempts,
                    AddressId = createBookingDto.AddressId
                };

                _logger.LogInformation("Booking entity created with IST times - Scheduled: {ScheduledTime}, TimeSlot: {TimeSlot}",
                    scheduledStartTime.ToString("yyyy-MM-dd HH:mm:ss"), createBookingDto.TimeSlot);

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Booking created successfully: {BookingId}", booking.Id);

                // ===== PAYMENT PROCESSING =====
                try
                {
                    _logger.LogInformation("Initiating payment for booking {BookingId}", booking.Id);

                    var paymentResult = await _paymentService.ProcessAdvancePaymentAsync(
                        booking.Id,
                        booking.TotalPrice.Amount,
                        booking.TotalPrice.Currency);

                    if (paymentResult.IsSuccess)
                    {
                        booking.Status = BookingStatus.Confirmed;
                        booking.PaymentAttempts = 1;
                        _logger.LogInformation("Payment successful for booking {BookingId}, PaymentId: {PaymentId}",
                            booking.Id, paymentResult.PaymentId);
                    }
                    else
                    {
                        booking.PaymentAttempts = 1;
                        _logger.LogWarning("Payment failed for booking {BookingId}: {Reason}",
                            booking.Id, paymentResult.FailureReason);
                        // Keep as Pending for retry
                    }

                    booking.UpdatedAt = GetIndianStandardTime();

                    // Update the booking with payment status
                    _context.Bookings.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (Exception paymentEx)
                {
                    _logger.LogError(paymentEx, "Payment processing failed for booking {BookingId}", booking.Id);
                    // Booking remains in Pending status for retry
                }

                return await GetBookingByIdAsync(booking.Id) ?? throw new InvalidOperationException("Failed to retrieve created booking");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking with form data");
                throw;
            }
        }

        public async Task<object> GetBookingPaymentAttemptsAsync(Guid bookingId)
        {
            try
            {
                var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId);
                if (booking == null)
                    return new { error = "Booking not found" };

                return new
                {
                    bookingId = bookingId,
                    status = booking.Status.ToString(),
                    paymentAttempts = booking.PaymentAttempts,
                    canRetry = booking.Status == Domain.Enums.BookingStatus.Pending,
                    maxAttempts = 4,
                    totalAmount = booking.TotalPrice.Amount,
                    advanceAmount = booking.TotalPrice.Amount * 0.5m
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment attempts for booking: {BookingId}", bookingId);
                throw;
            }
        }

        public async Task<bool> IsFirstTimeCustomerAsync(Guid customerId)
        {
            try
            {
                var existingBookings = await _context.Bookings
                    .Where(b => b.CustomerId == customerId &&
                               (b.Status == Domain.Enums.BookingStatus.Completed ||
                                b.Status == Domain.Enums.BookingStatus.Confirmed))
                    .CountAsync();

                return existingBookings == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking first-time customer status: {CustomerId}", customerId);
                throw;
            }
        }

        // ===== PRIVATE HELPER METHODS =====

        private static BookingResponseDto MapToResponseDto(Domain.Entities.Booking booking)
        {
            return new BookingResponseDto
            {
                Id = booking.Id,
                CustomerId = booking.CustomerId,
                WorkerId = booking.WorkerId,
                ServiceId = booking.ServiceId,
                ServiceName = booking.Service?.Name ?? "Unknown Service",
                ScheduleId = booking.ScheduleId,
                Status = booking.Status,
                TotalPriceAmount = booking.TotalPrice.Amount,
                TotalPriceCurrency = booking.TotalPrice.Currency,
                BookingTime = booking.BookingTime,
                ScheduledStartTime = booking.ScheduledStartTime,
                ScheduledEndTime = booking.ScheduledEndTime,
                BufferBefore = booking.BufferBefore,
                BufferAfter = booking.BufferAfter,
                IsLoyaltyApplied = booking.IsLoyaltyApplied,
                EnterpriseContractId = booking.EnterpriseContractId,
                CreatedAt = booking.CreatedAt,
                UpdatedAt = booking.UpdatedAt
            };
        }

        private string GetServiceCategory(string serviceName)
        {
            if (string.IsNullOrEmpty(serviceName))
                return "house";

            return serviceName.ToLower() switch
            {
                var name when name.Contains("house") => "house",
                var name when name.Contains("office") => "office",
                var name when name.Contains("commercial") => "commercial",
                var name when name.Contains("residential") => "residential",
                var name when name.Contains("window") => "window",
                var name when name.Contains("carpet") => "carpet",
                var name when name.Contains("floor") => "floor",
                var name when name.Contains("car") => "car",
                _ => "house"
            };
        }

        private async Task<Guid> MapServiceCategoryToIdAsync(string category, string complexity)
        {
            try
            {
                var serviceName = GetServiceNameFromCategory(category, complexity);

                // Try to find existing service by name
                var existingService = await _context.Services
                    .FirstOrDefaultAsync(s => s.Name.ToLower() == serviceName.ToLower());

                if (existingService != null)
                {
                    _logger.LogInformation("Found existing service: {ServiceName}", serviceName);
                    return existingService.Id;
                }

                // If not found, create a new service
                var currentISTTime = GetIndianStandardTime();
                var newService = new Domain.Entities.Service
                {
                    Id = Guid.NewGuid(),
                    Name = serviceName,
                    Description = $"{complexity} {category} cleaning service",
                    BasePrice = new Money(GetBasePriceForService(category, complexity), "INR"),
                    EstimatedDuration = GetServiceDuration(category, complexity),
                    CategoryId = Guid.NewGuid(), // Or use a real category mapping if you have one
                    CreatedAt = currentISTTime
                };

                _context.Services.Add(newService);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new service: {ServiceId} - {ServiceName}", newService.Id, serviceName);

                return newService.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error mapping service category to ID: {Category}, {Complexity}", category, complexity);

                // Optional fallback: return ID of first available service
                var defaultService = await _context.Services.FirstOrDefaultAsync();
                if (defaultService != null)
                {
                    _logger.LogWarning("Falling back to default service ID: {ServiceId}", defaultService.Id);
                    return defaultService.Id;
                }

                // If no services exist at all
                // If no services exist at all
                throw new InvalidOperationException("No services available in the database, and creation failed.");
            }
        }

        private string GetServiceNameFromCategory(string category, string complexity)
        {
            var baseName = category.ToLower() switch
            {
                "house" => "House Cleaning",
                "office" => "Office Cleaning",
                "commercial" => "Commercial Cleaning",
                "residential" => "Residential Cleaning",
                "window" => "Window Cleaning",
                "carpet" => "Carpet Cleaning",
                "floor" => "Floor Cleaning",
                "car" => "Car Cleaning",
                _ => "House Cleaning"
            };

            var complexityPrefix = complexity.ToLower() switch
            {
                "basic" => "Basic",
                "moderate" => "Standard",
                "advanced" => "Premium",
                _ => "Standard"
            };

            return $"{complexityPrefix} {baseName}";
        }

        private decimal GetBasePriceForService(string category, string complexity)
        {
            var basePrice = category.ToLower() switch
            {
                "house" => 1199m,
                "office" => 1999m,
                "commercial" => 3499m,
                "residential" => 1499m,
                "window" => 800m,
                "carpet" => 599m,
                "floor" => 799m,
                "car" => 999m,
                _ => 1199m
            };

            var multiplier = complexity.ToLower() switch
            {
                "basic" => 0.8m,
                "moderate" => 1.0m,
                "advanced" => 1.5m,
                _ => 1.0m
            };

            return basePrice * multiplier;
        }

        private TimeSpan GetServiceDuration(string category, string complexity)
        {
            var baseDuration = category.ToLower() switch
            {
                "house" => TimeSpan.FromHours(2),
                "office" => TimeSpan.FromHours(3),
                "commercial" => TimeSpan.FromHours(4),
                "residential" => TimeSpan.FromHours(2.5),
                "window" => TimeSpan.FromHours(1),
                "carpet" => TimeSpan.FromHours(1.5),
                "floor" => TimeSpan.FromHours(2),
                "car" => TimeSpan.FromHours(1),
                _ => TimeSpan.FromHours(2)
            };

            var multiplier = complexity.ToLower() switch
            {
                "basic" => 0.8,
                "moderate" => 1.0,
                "advanced" => 1.5,
                _ => 1.0
            };

            return TimeSpan.FromTicks((long)(baseDuration.Ticks * multiplier));
        }

        private IEnumerable<ServiceDto> GetDefaultServices()
        {
            // Return default services based on your pricing table when database is empty
            return new List<ServiceDto>
            {
                new() { Id = Guid.NewGuid(), Category = "house", Name = "House Cleaning", BasePrice = 1199m, Currency = "INR", EstimatedDuration = TimeSpan.FromHours(2), IsActive = true },
                new() { Id = Guid.NewGuid(), Category = "office", Name = "Office Cleaning", BasePrice = 1999m, Currency = "INR", EstimatedDuration = TimeSpan.FromHours(3), IsActive = true },
                new() { Id = Guid.NewGuid(), Category = "commercial", Name = "Commercial Cleaning", BasePrice = 3499m, Currency = "INR", EstimatedDuration = TimeSpan.FromHours(4), IsActive = true },
                new() { Id = Guid.NewGuid(), Category = "residential", Name = "Residential Cleaning", BasePrice = 1499m, Currency = "INR", EstimatedDuration = TimeSpan.FromHours(2.5), IsActive = true },
                new() { Id = Guid.NewGuid(), Category = "window", Name = "Window Cleaning", BasePrice = 800m, Currency = "INR", EstimatedDuration = TimeSpan.FromHours(1), IsActive = true },
                new() { Id = Guid.NewGuid(), Category = "carpet", Name = "Carpet Cleaning", BasePrice = 599m, Currency = "INR", EstimatedDuration = TimeSpan.FromHours(1.5), IsActive = true },
                new() { Id = Guid.NewGuid(), Category = "floor", Name = "Floor Cleaning", BasePrice = 799m, Currency = "INR", EstimatedDuration = TimeSpan.FromHours(2), IsActive = true },
                new() { Id = Guid.NewGuid(), Category = "car", Name = "Car Cleaning", BasePrice = 999m, Currency = "INR", EstimatedDuration = TimeSpan.FromHours(1), IsActive = true }
            };
        }

        public async Task<bool> ConfirmBookingAsync(Guid bookingId)
        {
            try
            {
                var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId);
                if (booking == null)
                    return false;

                // Process payment
                var paymentResult = await _paymentService.ProcessAdvancePaymentAsync(
                    bookingId,
                    booking.TotalPrice.Amount,
                    booking.TotalPrice.Currency);

                if (paymentResult.IsSuccess)
                {
                    booking.Status = BookingStatus.Confirmed;
                    booking.UpdatedAt = GetIndianStandardTime();

                    _logger.LogInformation("Booking {BookingId} confirmed with payment {PaymentId}",
                        bookingId, paymentResult.PaymentId);
                }
                else
                {
                    booking.Status = BookingStatus.Cancelled;
                    booking.UpdatedAt = GetIndianStandardTime();

                    _logger.LogWarning("Booking {BookingId} cancelled due to payment failure: {Reason}",
                        bookingId, paymentResult.FailureReason);
                }

                await _context.SaveChangesAsync();
                return paymentResult.IsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming booking: {BookingId}", bookingId);
                throw;
            }
        }


        public async Task<BookingResponseDto?> NewUpdateBookingAsync(Guid id, NewUpdateBookingDto newUpdateBookingDto)
        {
            try
            {
                // First, check if booking exists
                var exists = await _context.Bookings.AnyAsync(b => b.Id == id);
                if (!exists)
                {
                    _logger.LogWarning("Booking not found: {BookingId}", id);
                    return null;
                }

                // Get the booking without tracking to validate status
                var currentBooking = await _context.Bookings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == id);

                // Build dynamic update query
                var parameters = new List<object>();
                var setClauses = new List<string>();
                var paramIndex = 0;

                if (newUpdateBookingDto.WorkerId.HasValue)
                {
                    setClauses.Add($"WorkerId = @p{paramIndex}");
                    parameters.Add(newUpdateBookingDto.WorkerId.Value);
                    paramIndex++;
                }

              
                parameters.Add(id);

                // Execute raw SQL update
                var sql = $"UPDATE Bookings SET {string.Join(", ", setClauses)} WHERE Id = @p{paramIndex}";
                var rowsAffected = await _context.Database.ExecuteSqlRawAsync(sql, parameters.ToArray());

                _logger.LogInformation("Updated {RowsAffected} rows for booking {BookingId}", rowsAffected, id);

                // Fetch and return the updated booking
                return await GetBookingByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating booking: {BookingId}", id);
                throw;
            }
        }

    }
}