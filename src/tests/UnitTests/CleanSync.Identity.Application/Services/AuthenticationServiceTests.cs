using System;
using System.Threading.Tasks;
using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.DTOs.Response;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CleanSync.Identity.Application.Tests.Services
{
    /// <summary>
    /// Test suite for AuthenticationService covering login, logout, and authentication flows
    /// </summary>
    public class AuthenticationServiceTests
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<ITokenService> _mockTokenService;
        private readonly Mock<ISessionService> _mockSessionService;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly Mock<ILogger<AuthenticationService>> _mockLogger;
        private readonly AuthenticationService _authService;

        public AuthenticationServiceTests()
        {
            _mockUserService = new Mock<IUserService>();
            _mockTokenService = new Mock<ITokenService>();
            _mockSessionService = new Mock<ISessionService>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _mockAuditService = new Mock<IAuditService>();
            _mockEmailService = new Mock<IEmailService>();
            _mockLogger = new Mock<ILogger<AuthenticationService>>();

            _authService = new AuthenticationService(
                _mockUserService.Object,
                _mockTokenService.Object,
                _mockSessionService.Object,
                _mockPasswordHasher.Object,
                _mockAuditService.Object,
                _mockEmailService.Object,
                _mockLogger.Object
            );
        }

        #region Login Tests

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ShouldReturnAuthResponse()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "user@example.com",
                Password = "ValidP@ssw0rd!",
                RememberMe = true,
                DeviceInfo = new DeviceInfoDto
                {
                    DeviceId = "device123",
                    UserAgent = "Mozilla/5.0",
                    IpAddress = "192.168.1.1"
                }
            };

            var user = CreateValidUser();
            var expectedTokens = CreateTokenResponse();

            _mockUserService.Setup(x => x.GetUserByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.VerifyPassword(user.PasswordHash, loginDto.Password))
                .Returns(true);

            _mockTokenService.Setup(x => x.GenerateTokensAsync(user, loginDto.RememberMe))
                .ReturnsAsync(expectedTokens);

            _mockSessionService.Setup(x => x.CreateSessionAsync(
                user.UserId,
                loginDto.DeviceInfo,
                expectedTokens.RefreshToken))
                .ReturnsAsync(Guid.NewGuid());

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Tokens.Should().BeEquivalentTo(expectedTokens);
            result.User.Should().NotBeNull();
            result.User.Email.Should().Be(user.Email);
            result.RequiresMfa.Should().BeFalse();

            // Verify service calls
            _mockUserService.Verify(x => x.ResetFailedLoginAttemptsAsync(user.UserId), Times.Once);
            _mockUserService.Verify(x => x.UpdateLastLoginAsync(user.UserId), Times.Once);
            _mockAuditService.Verify(x => x.LogAuthenticationAsync(
                user.UserId,
                "Login",
                true,
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_WithInvalidPassword_ShouldIncrementFailedAttempts()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "user@example.com",
                Password = "WrongPassword!"
            };

            var user = CreateValidUser();
            user.FailedLoginAttempts = 2;

            _mockUserService.Setup(x => x.GetUserByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.VerifyPassword(user.PasswordHash, loginDto.Password))
                .Returns(false);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Error.Should().Be("Invalid email or password");
            result.RemainingAttempts.Should().Be(2); // 5 - 3 = 2

            _mockUserService.Verify(x => x.IncrementFailedLoginAttemptsAsync(user.UserId), Times.Once);
            _mockAuditService.Verify(x => x.LogAuthenticationAsync(
                user.UserId,
                "Failed Login",
                false,
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_ExceedingFailedAttempts_ShouldLockAccount()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "user@example.com",
                Password = "WrongPassword!"
            };

            var user = CreateValidUser();
            user.FailedLoginAttempts = 4; // One more will lock

            _mockUserService.Setup(x => x.GetUserByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.VerifyPassword(user.PasswordHash, loginDto.Password))
                .Returns(false);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Account has been locked");

            _mockUserService.Verify(x => x.LockAccountAsync(
                user.UserId,
                TimeSpan.FromMinutes(30)), Times.Once);

            _mockEmailService.Verify(x => x.SendAccountLockedEmailAsync(
                user.Email,
                It.IsAny<DateTime>()), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_WithLockedAccount_ShouldReturnLockError()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "user@example.com",
                Password = "ValidP@ssw0rd!"
            };

            var user = CreateValidUser();
            user.IsLocked = true;
            user.LockedUntil = DateTime.UtcNow.AddMinutes(20);

            _mockUserService.Setup(x => x.GetUserByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Account is locked");
            result.LockedUntil.Should().Be(user.LockedUntil);

            // Password should not be checked for locked accounts
            _mockPasswordHasher.Verify(x => x.VerifyPassword(
                It.IsAny<string>(),
                It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WithUnverifiedEmail_ShouldReturnVerificationError()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "user@example.com",
                Password = "ValidP@ssw0rd!"
            };

            var user = CreateValidUser();
            user.IsEmailVerified = false;

            _mockUserService.Setup(x => x.GetUserByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.VerifyPassword(user.PasswordHash, loginDto.Password))
                .Returns(true);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Be("Email not verified");
            result.RequiresEmailVerification.Should().BeTrue();
            result.UserId.Should().Be(user.UserId);

            // No session should be created
            _mockSessionService.Verify(x => x.CreateSessionAsync(
                It.IsAny<Guid>(),
                It.IsAny<DeviceInfoDto>(),
                It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WithMfaEnabled_ShouldInitiateMfaFlow()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "user@example.com",
                Password = "ValidP@ssw0rd!"
            };

            var user = CreateValidUser();
            user.IsMfaEnabled = true;
            user.MfaType = "TOTP";

            _mockUserService.Setup(x => x.GetUserByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.VerifyPassword(user.PasswordHash, loginDto.Password))
                .Returns(true);

            _mockTokenService.Setup(x => x.GenerateMfaChallengeTokenAsync(user.UserId))
                .ReturnsAsync("mfa_challenge_token");

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            result.Success.Should().BeTrue();
            result.RequiresMfa.Should().BeTrue();
            result.MfaChallengeToken.Should().Be("mfa_challenge_token");
            result.MfaType.Should().Be("TOTP");
            result.Tokens.Should().BeNull(); // No tokens until MFA completed

            _mockSessionService.Verify(x => x.CreateTemporaryMfaSessionAsync(
                user.UserId,
                "mfa_challenge_token"), Times.Once);
        }

        #endregion

        #region Logout Tests

        [Fact]
        public async Task LogoutAsync_WithValidSession_ShouldRevokeTokensAndTerminateSession()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var sessionId = Guid.NewGuid();
            var accessToken = "valid_access_token";
            var refreshToken = "valid_refresh_token";

            _mockSessionService.Setup(x => x.GetSessionByIdAsync(sessionId))
                .ReturnsAsync(new Session
                {
                    SessionId = sessionId,
                    UserId = userId,
                    IsActive = true
                });

            // Act
            var result = await _authService.LogoutAsync(userId, sessionId, accessToken, refreshToken);

            // Assert
            result.Should().BeTrue();

            _mockTokenService.Verify(x => x.RevokeTokenAsync(accessToken), Times.Once);
            _mockTokenService.Verify(x => x.RevokeTokenAsync(refreshToken), Times.Once);
            _mockSessionService.Verify(x => x.TerminateSessionAsync(sessionId), Times.Once);
            _mockAuditService.Verify(x => x.LogAuthenticationAsync(
                userId,
                "Logout",
                true,
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task LogoutAsync_WithInvalidSession_ShouldStillRevokeTokens()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var sessionId = Guid.NewGuid();
            var accessToken = "valid_access_token";
            var refreshToken = "valid_refresh_token";

            _mockSessionService.Setup(x => x.GetSessionByIdAsync(sessionId))
                .ReturnsAsync((Session)null);

            // Act
            var result = await _authService.LogoutAsync(userId, sessionId, accessToken, refreshToken);

            // Assert
            result.Should().BeTrue();

            // Tokens should still be revoked even if session not found
            _mockTokenService.Verify(x => x.RevokeTokenAsync(accessToken), Times.Once);
            _mockTokenService.Verify(x => x.RevokeTokenAsync(refreshToken), Times.Once);
        }

        #endregion

        #region Helper Methods

        private User CreateValidUser()
        {
            return new User
            {
                UserId = Guid.NewGuid(),
                Email = "user@example.com",
                PasswordHash = "hashed_password",
                FirstName = "John",
                LastName = "Doe",
                IsEmailVerified = true,
                IsLocked = false,
                FailedLoginAttempts = 0,
                CreatedAt = DateTime.UtcNow
            };
        }

        private TokenResponseDto CreateTokenResponse()
        {
            return new TokenResponseDto
            {
                AccessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
                RefreshToken = "refresh_token_guid",
                ExpiresIn = 900,
                TokenType = "Bearer"
            };
        }

        #endregion
    }
}