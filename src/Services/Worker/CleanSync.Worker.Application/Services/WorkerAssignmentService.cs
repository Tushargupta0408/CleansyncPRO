using CleanSync.Worker.Domain.Entities;
using CleanSync.Worker.Domain.Interfaces;
using CleanSync.Worker.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace CleanSync.Worker.Application.Services
{
    public interface IWorkerAssignmentService
    {
        Task<List<AssignWorkerResponse>> AssignWorkersToBookingsAsync();
        Task<AssignWorkerResponse> AssignWorkerToBookingAsync(string bookingId);
    }

    public class WorkerAssignmentService : IWorkerAssignmentService
    {
        private readonly IBookingService _bookingService;
        private readonly IIdentityService _identityService;
        private readonly ILogger<WorkerAssignmentService> _logger;

        public WorkerAssignmentService(
            IBookingService bookingService,
            IIdentityService identityService,
            ILogger<WorkerAssignmentService> logger)
        {
            _bookingService = bookingService;
            _identityService = identityService;
            _logger = logger;
        }

        public async Task<List<AssignWorkerResponse>> AssignWorkersToBookingsAsync()
        {
            var responses = new List<AssignWorkerResponse>();

            try
            {
                // Step 1: Get unassigned bookings (workerId = null, status = 1)
                var unassignedBookings = await _bookingService.GetUnassignedBookingsAsync();

                if (!unassignedBookings.Any())
                {
                    _logger.LogInformation("No unassigned bookings found");
                    return responses;
                }

                // Step 2: Fetch all workers directly from Identity API
                var allWorkers = await _identityService.GetAllWorkersAsync();

                if (allWorkers == null || !allWorkers.Any())
                {
                    _logger.LogWarning("No workers found from Identity API");
                    return responses;
                }

                // Step 3: Assign workers to bookings (round-robin)
                int workerIndex = 0;
                foreach (var booking in unassignedBookings)
                {
                    var assignedWorker = allWorkers[workerIndex % allWorkers.Count];

                    var success = await _bookingService.UpdateBookingAsync(
                        booking.Id,
                        assignedWorker.UserId,   // ✅ using UserId instead of Id
                        2                        // status = 2 → assigned
                    );

                    responses.Add(new AssignWorkerResponse
                    {
                        Success = success,
                        BookingId = booking.Id,
                        WorkerId = success ? assignedWorker.UserId : null,
                        Message = success
                            ? $"Worker {assignedWorker.FirstName} {assignedWorker.LastName} assigned successfully"
                            : "Failed to assign worker"
                    });

                    if (success)
                    {
                        _logger.LogInformation(
                            $"Assigned worker {assignedWorker.UserId} ({assignedWorker.FirstName} {assignedWorker.LastName}) to booking {booking.Id}");
                    }

                    workerIndex++;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while assigning workers to bookings");
                responses.Add(new AssignWorkerResponse
                {
                    Success = false,
                    Message = "Internal error occurred during assignment"
                });
            }

            return responses;
        }

        public async Task<AssignWorkerResponse> AssignWorkerToBookingAsync(string bookingId)
        {
            try
            {
                // Step 1: Get all workers from Identity API
                var allWorkers = await _identityService.GetAllWorkersAsync();

                if (allWorkers == null || !allWorkers.Any())
                {
                    return new AssignWorkerResponse
                    {
                        Success = false,
                        BookingId = bookingId,
                        Message = "No workers found"
                    };
                }

                // Step 2: Pick the first worker (simple allocation strategy)
                var selectedWorker = allWorkers.First();

                var success = await _bookingService.UpdateBookingAsync(
                    bookingId,
                    selectedWorker.UserId,  // ✅ using UserId
                    2
                );

                return new AssignWorkerResponse
                {
                    Success = success,
                    BookingId = bookingId,
                    WorkerId = success ? selectedWorker.UserId : null,
                    Message = success
                        ? $"Worker {selectedWorker.FirstName} {selectedWorker.LastName} assigned successfully"
                        : "Failed to update booking"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error assigning worker to booking {bookingId}");
                return new AssignWorkerResponse
                {
                    Success = false,
                    BookingId = bookingId,
                    Message = "Internal error occurred"
                };
            }
        }
    }
}
