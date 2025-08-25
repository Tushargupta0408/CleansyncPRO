using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.DTOs.Response;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CleanSync.Identity.Application.Tests.Services
{
    /// <summary>
    /// Test suite for Session Management service
    /// </summary>
    public class SessionServiceTests
    {
        private readonly Mock<ISessionRepository> _mockSessionRepository;
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly Mock<IGeoLocationService> _mockGeoLocationService;
        private readonly Mock<IDeviceFingerprintService> _mockDeviceFingerprintService;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<ILogger<SessionService>> _mockLogger;
        private readonly SessionService _sessionService;

        public SessionServiceTests()
        {
            _mockSessionRepository = new Mock<ISessionRepository>();
            _mockUserService = new Mock<IUserService>();
            _mockCacheService = new Mock<ICacheService>();
            _mockGeoLocationService = new Mock<IGeoLocationService>();
            _mockDeviceFingerprintService = new Mock<IDeviceFingerprintService>();
            _mockAuditService = new Mock<IAuditService>();
            _mockConfiguration = new Mock<IConfiguration>();
            _mockLogger = new Mock<ILogger<SessionService>>();

            // Setup configuration
            _mockConfiguration.Setup(x => x["Session:MaxConcurrent"]).Returns("3");
            _mockConfiguration.Setup(x => x["Session:IdleTimeout"]).Returns("30");
            _mockConfiguration.Setup(x => x["Session:AbsoluteTimeout"]).Returns("480");

            _sessionService = new SessionService(
                _mockSessionRepository.Object,
                _mockUserService.Object,
                _mockCacheService.Object,
                _mockGeoLocationService.Object,
                _mockDeviceFingerprintService.Object,
                _mockAuditService.Object,
                _mockConfiguration.Object,
                _mockLogger.Object
            );
        }

        #region Session Creation Tests

        [Fact]
        public async Task CreateSession_WithValidData_ShouldCreateNewSession()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var deviceInfo = new DeviceInfoDto
            {
                DeviceId = "device123",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)",
                IpAddress = "192.168.1.100",
                DeviceName = "John's Laptop"
            };
            var refreshToken = "refresh_token_123";

            var location = new GeoLocation
            {
                Country = "United States",
                City = "New York",
                Latitude = 40.7128,
                Longitude = -74.0060
            };

            _mockGeoLocationService.Setup(x => x.GetLocationFromIpAsync(deviceInfo.IpAddress))
                .ReturnsAsync(location);

            _mockDeviceFingerprintService.Setup(x => x.GenerateFingerprintAsync(deviceInfo))
                .ReturnsAsync("fingerprint_hash_123");

            var expectedSession = new Session
            {
                SessionId = Guid.NewGuid(),
                UserId = userId,
                DeviceFingerprint = "fingerprint_hash_123",
                IpAddress = deviceInfo.IpAddress,
                UserAgent = deviceInfo.UserAgent,
                Location = $"{location.City}, {location.Country}",
                CreatedAt = DateTime.UtcNow,
                LastActivityAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(480),
                IsActive = true
            };

            _mockSessionRepository.Setup(x => x.CreateAsync(It.IsAny<Session>()))
                .ReturnsAsync(expectedSession);

            // Act
            var result = await _sessionService.CreateSessionAsync(userId, deviceInfo, refreshToken);

            // Assert
            result.Should().NotBe(Guid.Empty);

            _mockSessionRepository.Verify(x => x.CreateAsync(It.Is<Session>(s =>
                s.UserId == userId &&
                s.DeviceFingerprint == "fingerprint_hash_123" &&
                s.RefreshToken == refreshToken &&
                s.IsActive == true
            )), Times.Once);

            _mockCacheService.Verify(x => x.SetAsync(
                $"session:{expectedSession.SessionId}",
                It.IsAny<Session>(),
                It.IsAny<TimeSpan>()), Times.Once);
        }

        [Fact]
        public async Task CreateSession_ExceedingConcurrentLimit_ShouldTerminateOldest()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var deviceInfo = new DeviceInfoDto
            {
                DeviceId = "device_new",
                UserAgent = "Mozilla/5.0",
                IpAddress = "192.168.1.100"
            };

            var existingSessions = new List<Session>
            {
                new Session { SessionId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow.AddHours(-3), IsActive = true },
                new Session { SessionId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow.AddHours(-2), IsActive = true },
                new Session { SessionId = Guid.NewGuid(), CreatedAt = DateTime.UtcNow.AddHours(-1), IsActive = true }
            };

            _mockSessionRepository.Setup(x => x.GetActiveSessionsByUserIdAsync(userId))
                .ReturnsAsync(existingSessions);

            // Act
            await _sessionService.CreateSessionAsync(userId, deviceInfo, "refresh_token");

            // Assert
            // Verify oldest session was terminated
            var oldestSession = existingSessions.OrderBy(s => s.CreatedAt).First();
            _mockSessionRepository.Verify(x => x.TerminateSessionAsync(oldestSession.SessionId), Times.Once);

            // Verify notification was sent
            _mockUserService.Verify(x => x.NotifySessionTerminatedAsync(
                userId,
                "Session terminated due to concurrent session limit",
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task CreateSession_WithTrustedDevice_ShouldExtendExpiry()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var deviceInfo = new DeviceInfoDto
            {
                DeviceId = "trusted_device",
                UserAgent = "Mozilla/5.0",
                IpAddress = "192.168.1.100"
            };

            var trustedDevice = new TrustedDevice
            {
                DeviceId = "trusted_device",
                UserId = userId,
                TrustedAt = DateTime.UtcNow.AddDays(-5),
                LastUsedAt = DateTime.UtcNow.AddDays(-1)
            };

            _mockDeviceFingerprintService.Setup(x => x.IsTrustedDeviceAsync(userId, deviceInfo.DeviceId))
                .ReturnsAsync(true);

            _mockSessionRepository.Setup(x => x.GetTrustedDeviceAsync(userId, deviceInfo.DeviceId))
                .ReturnsAsync(trustedDevice);

            // Act
            var sessionId = await _sessionService.CreateSessionAsync(userId, deviceInfo, "refresh_token");

            // Assert
            _mockSessionRepository.Verify(x => x.CreateAsync(It.Is<Session>(s =>
                s.ExpiresAt > DateTime.UtcNow.AddDays(29) // Extended expiry for trusted devices
            )), Times.Once);

            _mockSessionRepository.Verify(x => x.UpdateTrustedDeviceLastUsedAsync(
                userId,
                deviceInfo.DeviceId), Times.Once);
        }

        #endregion

        #region Session Validation Tests

        [Fact]
        public async Task ValidateSession_WithActiveSession_ShouldReturnValid()
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var session = new Session
            {
                SessionId = sessionId,
                UserId = Guid.NewGuid(),
                IsActive = true,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                LastActivityAt = DateTime.UtcNow.AddMinutes(-10)
            };

            _mockCacheService.Setup(x => x.GetAsync<Session>($"session:{sessionId}"))
                .ReturnsAsync(session);

            // Act
            var result = await _sessionService.ValidateSessionAsync(sessionId);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Session.Should().NotBeNull();
            result.Session.SessionId.Should().Be(sessionId);
        }

        [Fact]
        public async Task ValidateSession_WithExpiredSession_ShouldReturnInvalid()
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var session = new Session
            {
                SessionId = sessionId,
                IsActive = true,
                ExpiresAt = DateTime.UtcNow.AddMinutes(-1) // Expired
            };

            _mockCacheService.Setup(x => x.GetAsync<Session>($"session:{sessionId}"))
                .ReturnsAsync(session);

            // Act
            var result = await _sessionService.ValidateSessionAsync(sessionId);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Reason.Should().Be("Session expired");

            _mockSessionRepository.Verify(x => x.TerminateSessionAsync(sessionId), Times.Once);
        }

        [Fact]
        public async Task ValidateSession_WithIdleTimeout_ShouldTerminateSession()
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var session = new Session
            {
                SessionId = sessionId,
                IsActive = true,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                LastActivityAt = DateTime.UtcNow.AddMinutes(-35) // Idle for 35 minutes
            };

            _mockCacheService.Setup(x => x.GetAsync<Session>($"session:{sessionId}"))
                .ReturnsAsync(session);

            // Act
            var result = await _sessionService.ValidateSessionAsync(sessionId);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Reason.Should().Be("Session idle timeout");

            _mockSessionRepository.Verify(x => x.TerminateSessionAsync(sessionId), Times.Once);
        }

        #endregion

        #region Suspicious Activity Detection Tests

        [Fact]
        public async Task DetectSuspiciousActivity_WithRapidLocationChange_ShouldFlagAsSuspicious()
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var currentActivity = new SessionActivity
            {
                SessionId = sessionId,
                IpAddress = "185.10.68.100",
                Location = "Moscow, Russia",
                Timestamp = DateTime.UtcNow
            };

            var lastActivity = new SessionActivity
            {
                SessionId = sessionId,
                IpAddress = "192.168.1.100",
                Location = "New York, United States",
                Timestamp = DateTime.UtcNow.AddMinutes(-10) // 10 minutes ago
            };

            _mockSessionRepository.Setup(x => x.GetLastActivityAsync(sessionId))
                .ReturnsAsync(lastActivity);

            _mockGeoLocationService.Setup(x => x.CalculateDistanceAsync(
                "New York, United States",
                "Moscow, Russia"))
                .ReturnsAsync(7500); // 7500 km apart

            // Act
            var result = await _sessionService.DetectSuspiciousActivityAsync(sessionId, currentActivity);

            // Assert
            result.IsSuspicious.Should().BeTrue();
            result.Reason.Should().Contain("Rapid location change");
            result.RiskScore.Should().BeGreaterThan(0.8);

            _mockAuditService.Verify(x => x.LogSecurityEventAsync(
                It.IsAny<Guid>(),
                "SuspiciousActivity",
                SecurityEventType.RapidLocationChange,
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task DetectSuspiciousActivity_WithHighRequestRate_ShouldFlagAsSuspicious()
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var ipAddress = "192.168.1.100";

            var recentRequests = Enumerable.Range(0, 100)
                .Select(i => DateTime.UtcNow.AddSeconds(-i))
                .ToList();

            _mockCacheService.Setup(x => x.GetAsync<List<DateTime>>($"requests:{ipAddress}"))
                .ReturnsAsync(recentRequests);

            // Act
            var result = await _sessionService.CheckRateLimitAsync(ipAddress);

            // Assert
            result.IsBlocked.Should().BeTrue();
            result.Reason.Should().Contain("Rate limit exceeded");

            _mockCacheService.Verify(x => x.SetAsync(
                $"blocked:{ipAddress}",
                true,
                TimeSpan.FromMinutes(15)), Times.Once);
        }

        [Fact]
        public async Task DetectSuspiciousActivity_WithUnusualAccessPattern_ShouldFlagAsSuspicious()
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var currentActivity = new SessionActivity
            {
                SessionId = sessionId,
                Resource = "SensitiveData",
                Action = "BulkExport",
                Timestamp = DateTime.UtcNow.AddHours(-3) // 3 AM access
            };

            var userProfile = new UserActivityProfile
            {
                UserId = userId,
                TypicalWorkingHours = new TimeRange(9, 17), // 9 AM to 5 PM
                CommonResources = new[] { "Dashboard", "Reports" },
                AverageSessionDuration = TimeSpan.FromHours(2)
            };

            _mockUserService.Setup(x => x.GetActivityProfileAsync(userId))
                .ReturnsAsync(userProfile);

            // Act
            var result = await _sessionService.AnalyzeActivityPatternAsync(userId, currentActivity);

            // Assert
            result.IsAnomaly.Should().BeTrue();
            result.AnomalyScore.Should().BeGreaterThan(0.7);
            result.Factors.Should().Contain("Unusual access time");
            result.Factors.Should().Contain("Accessing uncommon resource");
        }

        #endregion

        #region Session Management Tests

        [Fact]
        public async Task TerminateSession_WithActiveSession_ShouldTerminateSuccessfully()
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var session = new Session
            {
                SessionId = sessionId,
                UserId = Guid.NewGuid(),
                IsActive = true,
                RefreshToken = "refresh_token_123"
            };

            _mockSessionRepository.Setup(x => x.GetByIdAsync(sessionId))
                .ReturnsAsync(session);

            // Act
            var result = await _sessionService.TerminateSessionAsync(sessionId);

            // Assert
            result.Should().BeTrue();

            _mockSessionRepository.Verify(x => x.TerminateSessionAsync(sessionId), Times.Once);
            _mockCacheService.Verify(x => x.RemoveAsync($"session:{sessionId}"), Times.Once);

            // Verify token revocation
            _mockCacheService.Verify(x => x.SetAsync(
                $"revoked:refresh:{session.RefreshToken}",
                true,
                It.IsAny<TimeSpan>()), Times.Once);
        }

        [Fact]
        public async Task TerminateAllUserSessions_ShouldTerminateAllActiveSessions()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var sessions = new List<Session>
            {
                new Session { SessionId = Guid.NewGuid(), UserId = userId, IsActive = true },
                new Session { SessionId = Guid.NewGuid(), UserId = userId, IsActive = true },
                new Session { SessionId = Guid.NewGuid(), UserId = userId, IsActive = false }
            };

            _mockSessionRepository.Setup(x => x.GetSessionsByUserIdAsync(userId))
                .ReturnsAsync(sessions);

            // Act
            var result = await _sessionService.TerminateAllUserSessionsAsync(userId);

            // Assert
            result.Should().Be(2); // Only active sessions

            foreach (var session in sessions.Where(s => s.IsActive))
            {
                _mockSessionRepository.Verify(x => x.TerminateSessionAsync(session.SessionId), Times.Once);
                _mockCacheService.Verify(x => x.RemoveAsync($"session:{session.SessionId}"), Times.Once);
            }
        }

        [Fact]
        [Fact]
        public async Task ExtendSession_WithValidSession_ShouldUpdateExpiry()
        {
            // Arrange
            var sessionId = Guid.NewGuid();
            var session = new Session
            {
                SessionId = sessionId,
                UserId = Guid.NewGuid(),
                IsActive = true,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                LastActivityAt = DateTime.UtcNow.AddMinutes(-5)
            };

            _mockSessionRepository.Setup(x => x.GetByIdAsync(sessionId))
                .ReturnsAsync(session);

            // Act
            var result = await _sessionService.ExtendSessionAsync(sessionId);

            // Assert
            result.Should().BeTrue();

            _mockSessionRepository.Verify(x => x.UpdateAsync(It.Is<Session>(s =>
                s.SessionId == sessionId &&
                s.LastActivityAt > session.LastActivityAt &&
                s.ExpiresAt > session.ExpiresAt
            )), Times.Once);

            _mockCacheService.Verify(x => x.SetAsync(
                $"session:{sessionId}",
                It.IsAny<Session>(),
                It.IsAny<TimeSpan>()), Times.Once);
        }

        #endregion

        #region Device Trust Management Tests

        [Fact]
        public async Task TrustDevice_WithValidDevice_ShouldAddToTrustedDevices()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var trustDeviceDto = new TrustDeviceDto
            {
                DeviceId = "device123",
                DeviceName = "John's Laptop",
                TrustDuration = 30 // days
            };

            _mockDeviceFingerprintService.Setup(x => x.IsTrustedDeviceAsync(userId, trustDeviceDto.DeviceId))
                .ReturnsAsync(false);

            // Act
            var result = await _sessionService.TrustDeviceAsync(userId, trustDeviceDto);

            // Assert
            result.Success.Should().BeTrue();
            result.TrustedUntil.Should().BeCloseTo(DateTime.UtcNow.AddDays(30), TimeSpan.FromSeconds(5));

            _mockSessionRepository.Verify(x => x.AddTrustedDeviceAsync(It.Is<TrustedDevice>(td =>
                td.UserId == userId &&
                td.DeviceId == trustDeviceDto.DeviceId &&
                td.DeviceName == trustDeviceDto.DeviceName
            )), Times.Once);
        }

        [Fact]
        public async Task RemoveTrustedDevice_ShouldRemoveAndTerminateSessions()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var deviceId = "device123";

            var deviceSessions = new List<Session>
            {
                new Session { SessionId = Guid.NewGuid(), DeviceId = deviceId, IsActive = true },
                new Session { SessionId = Guid.NewGuid(), DeviceId = deviceId, IsActive = true }
            };

            _mockSessionRepository.Setup(x => x.GetSessionsByDeviceIdAsync(userId, deviceId))
                .ReturnsAsync(deviceSessions);

            // Act
            var result = await _sessionService.RemoveTrustedDeviceAsync(userId, deviceId);

            // Assert
            result.Should().BeTrue();

            _mockSessionRepository.Verify(x => x.RemoveTrustedDeviceAsync(userId, deviceId), Times.Once);

            foreach (var session in deviceSessions)
            {
                _mockSessionRepository.Verify(x => x.TerminateSessionAsync(session.SessionId), Times.Once);
            }
        }

        #endregion

        #region Session Analytics Tests

        [Fact]
        public async Task GetSessionAnalytics_ShouldReturnDetailedMetrics()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var dateFrom = DateTime.UtcNow.AddDays(-30);
            var dateTo = DateTime.UtcNow;

            var sessions = new List<Session>
            {
                new Session
                {
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    LastActivityAt = DateTime.UtcNow.AddDays(-19),
                    Location = "New York, US",
                    DeviceType = "Desktop"
                },
                new Session
                {
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    LastActivityAt = DateTime.UtcNow.AddDays(-14),
                    Location = "London, UK",
                    DeviceType = "Mobile"
                },
                new Session
                {
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    LastActivityAt = DateTime.UtcNow.AddDays(-4),
                    Location = "New York, US",
                    DeviceType = "Desktop"
                }
            };

            _mockSessionRepository.Setup(x => x.GetSessionsByDateRangeAsync(userId, dateFrom, dateTo))
                .ReturnsAsync(sessions);

            // Act
            var analytics = await _sessionService.GetSessionAnalyticsAsync(userId, dateFrom, dateTo);

            // Assert
            analytics.Should().NotBeNull();
            analytics.TotalSessions.Should().Be(3);
            analytics.AverageSessionDuration.Should().BeGreaterThan(TimeSpan.Zero);
            analytics.LocationDistribution.Should().HaveCount(2);
            analytics.LocationDistribution["New York, US"].Should().Be(2);
            analytics.LocationDistribution["London, UK"].Should().Be(1);
            analytics.DeviceDistribution["Desktop"].Should().Be(2);
            analytics.DeviceDistribution["Mobile"].Should().Be(1);
        }

        #endregion
    }
}