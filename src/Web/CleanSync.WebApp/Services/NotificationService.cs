// CleanSync.WebApp/Services/NotificationService.cs
using Microsoft.AspNetCore.SignalR;
using CleanSync.WebApp.Hubs;
using System.Collections.Concurrent;

namespace CleanSync.WebApp.Services
{
    public class Notification
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = "info"; // info, success, warning, error
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
        public string? Icon { get; set; }
        public string? ActionUrl { get; set; }
    }

    public class NotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<NotificationService> _logger;

        // In-memory storage for notifications (per user)
        private static readonly ConcurrentDictionary<string, List<Notification>> _userNotifications = new();

        public NotificationService(IHubContext<NotificationHub> hubContext, ILogger<NotificationService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task AddNotificationAsync(string userId, string message, string type = "info", string? icon = null, string? actionUrl = null)
        {
            var notification = new Notification
            {
                Message = message,
                Type = type,
                Timestamp = DateTime.Now,
                Icon = icon,
                ActionUrl = actionUrl
            };

            // Add to in-memory storage
            _userNotifications.AddOrUpdate(userId,
                new List<Notification> { notification },
                (key, list) =>
                {
                list.Insert(0, notification);
                // Keep only last 50 notifications
                if (list.Count > 50)
                    {
                        list.RemoveRange(50, list.Count - 50);
                    }
                    return list;
                });

            // Send real-time notification via SignalR
            await _hubContext.Clients.Group($"user-{userId}").SendAsync("ReceiveNotification", notification);

            _logger.LogInformation($"Notification sent to user {userId}: {message}");
        }

        public List<Notification> GetUserNotifications(string userId, int count = 10)
        {
            if (_userNotifications.TryGetValue(userId, out var notifications))
            {
                return notifications.Take(count).ToList();
            }
            return new List<Notification>();
        }

        public int GetUnreadCount(string userId)
        {
            if (_userNotifications.TryGetValue(userId, out var notifications))
            {
                return notifications.Count(n => !n.IsRead);
            }
            return 0;
        }

        public void MarkAsRead(string userId, string notificationId)
        {
            if (_userNotifications.TryGetValue(userId, out var notifications))
            {
                var notification = notifications.FirstOrDefault(n => n.Id == notificationId);
                if (notification != null)
                {
                    notification.IsRead = true;
                }
            }
        }

        public void MarkAllAsRead(string userId)
        {
            if (_userNotifications.TryGetValue(userId, out var notifications))
            {
                notifications.ForEach(n => n.IsRead = true);
            }
        }

        // Helper methods for specific notification types
        public async Task NotifyBookingConfirmed(string userId, Guid bookingId, string serviceType)
        {
            await AddNotificationAsync(userId,
                $"Your {serviceType} booking has been confirmed!",
                "success",
                "ti ti-check-circle",
                $"/Customer/BookingConfirmation/{bookingId}");
        }

        public async Task NotifyWorkerAssigned(string userId, Guid bookingId, string workerName)
        {
            await AddNotificationAsync(userId,
                $"{workerName} has been assigned to your booking",
                "info",
                "ti ti-user-check",
                $"/Customer/BookingConfirmation/{bookingId}");
        }

        public async Task NotifyPaymentSuccess(string userId, decimal amount)
        {
            await AddNotificationAsync(userId,
                $"Payment of ₹{amount:F2} received successfully",
                "success",
                "ti ti-credit-card");
        }

        public async Task NotifyPaymentFailed(string userId, Guid bookingId)
        {
            await AddNotificationAsync(userId,
                "Payment failed. Please retry to confirm your booking.",
                "error",
                "ti ti-alert-circle",
                $"/Customer/BookingConfirmation/{bookingId}");
        }
    }
}