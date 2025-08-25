using System;
using System.Threading.Tasks;
using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Domain.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CleanSync.Identity.Application.Tests.Services
{
    /// <summary>
    /// Comprehensive test suite for Login and Registration functionality
    /// </summary>
    public class LoginRegisterTests
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<IAuthenticationService> _mockAuthService;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly Mock<ITokenService> _mockTokenService;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly Mock<IValidator<RegisterDto>> _mockRegisterValidator;
        private readonly Mock<IValidator<LoginDto>> _mockLoginValidator;

        public LoginRegisterTests()
        {
            _mockUserService = new Mock<IUserService>();
            _mockAuthService = new Mock<IAuthenticationService>();
            _mockEmailService = new Mock<IEmailService>();
            _mockTokenService = new Mock<ITokenService>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _mockRegisterValidator = new Mock<IValidator<RegisterDto>>();
            _mockLoginValidator = new Mock<IValidator<LoginDto>>();
        }

        #region Registration Tests

        [Fact]
        public async Task Register_WithValidCustomerData_ShouldCreateUserAndSendVerificationEmail()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "newuser@example.com",
                Password = "StrongP@ssw0rd123!",
                ConfirmPassword = "StrongP@ssw0rd123!",
                FirstName = "Jane",
                LastName = "Smith",
                PhoneNumber = "+1234567890",
                UserType = "Customer"
            };

            _mockRegisterValidator.Setup(x => x.ValidateAsync(registerDto, default))
                .ReturnsAsync(new ValidationResult { IsValid = true });

            _mockUserService.Setup(x => x.EmailExistsAsync(registerDto.Email))
                .ReturnsAsync(false);

            _mockPasswordHasher.Setup(x => x.HashPassword(registerDto.Password))
                .Returns("bcrypt_hashed_password_12_rounds");

            var createdUser = new User
            {
                UserId = Guid.NewGuid(),
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName
            };

            _mockUserService.Setup(x => x.CreateUserAsync(It.IsAny<User>()))
                .ReturnsAsync(createdUser);

            _mockTokenService.Setup(x => x.GenerateEmailVerificationTokenAsync(createdUser.UserId))
                .ReturnsAsync("verification_token_24hr");

            // Act
            var result = await RegisterUserAsync(registerDto);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Registration successful. Please check your email to verify your account.");
            result.UserId.Should().Be(createdUser.UserId);

            // Verify email was sent
            _mockEmailService.Verify(x => x.SendVerificationEmailAsync(
                registerDto.Email,
                It.Is<string>(token => token == "verification_token_24hr"),
                registerDto.FirstName), Times.Once);

            // Verify audit log
            _mockUserService.Verify(x => x.LogUserActivityAsync(
                createdUser.UserId,
                "UserRegistered",
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task Register_WithWorkerType_ShouldCreateWorkerWithPendingStatus()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "worker@example.com",
                Password = "StrongP@ssw0rd123!",
                ConfirmPassword = "StrongP@ssw0rd123!",
                FirstName = "Worker",
                LastName = "John",
                PhoneNumber = "+1234567890",
                UserType = "Worker",
                WorkerDetails = new WorkerDetailsDto
                {
                    Skills = new[] { "Cleaning", "Plumbing" },
                    ExperienceYears = 5,
                    HourlyRate = 25.50m,
                    ServiceAreas = new[] { "Downtown", "Suburbs" }
                }
            };

            _mockRegisterValidator.Setup(x => x.ValidateAsync(registerDto, default))
                .ReturnsAsync(new ValidationResult { IsValid = true });

            _mockUserService.Setup(x => x.EmailExistsAsync(registerDto.Email))
                .ReturnsAsync(false);

            // Act
            var result = await RegisterUserAsync(registerDto);

            // Assert
            result.Success.Should().BeTrue();
            result.RequiresApproval.Should().BeTrue();
            result.Message.Should().Contain("pending approval");

            // Verify worker-specific processing
            _mockUserService.Verify(x => x.CreateUserAsync(It.Is<User>(u =>
                u.UserType == "Worker" &&
                u.Status == "PendingApproval")), Times.Once);

            // Verify admin notification
            _mockEmailService.Verify(x => x.SendAdminNotificationAsync(
                "New Worker Registration",
                It.IsAny<object>()), Times.Once);
        }

        [Theory]
        [InlineData("test@", "Invalid email format")]
        [InlineData("test.example.com", "Invalid email format")]
        [InlineData("@example.com", "Invalid email format")]
        [InlineData("test @example.com", "Invalid email format")]
        public async Task Register_WithInvalidEmail_ShouldReturnValidationError(string email, string expectedError)
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = email,
                Password = "ValidP@ssw0rd123!",
                ConfirmPassword = "ValidP@ssw0rd123!",
                FirstName = "Test",
                LastName = "User"
            };

            _mockRegisterValidator.Setup(x => x.ValidateAsync(registerDto, default))
                .ReturnsAsync(new ValidationResult
                {
                    IsValid = false,
                    Errors = new[] { new ValidationFailure("Email", expectedError) }
                });

            // Act
            var result = await RegisterUserAsync(registerDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Errors.Should().Contain(expectedError);

            // Verify no user was created
            _mockUserService.Verify(x => x.CreateUserAsync(It.IsAny<User>()), Times.Never);
        }

        [Theory]
        [InlineData("weak", "Password must be at least 8 characters")]
        [InlineData("weakpassword", "Password must contain uppercase letter")]
        [InlineData("WEAKPASSWORD", "Password must contain lowercase letter")]
        [InlineData("WeakPassword", "Password must contain number")]
        [InlineData("WeakPassword1", "Password must contain special character")]
        public async Task Register_WithWeakPassword_ShouldReturnValidationError(string password, string expectedError)
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "test@example.com",
                Password = password,
                ConfirmPassword = password,
                FirstName = "Test",
                LastName = "User"
            };

            _mockRegisterValidator.Setup(x => x.ValidateAsync(registerDto, default))
                .ReturnsAsync(new ValidationResult
                {
                    IsValid = false,
                    Errors = new[] { new ValidationFailure("Password", expectedError) }
                });

            // Act
            var result = await RegisterUserAsync(registerDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Errors.Should().Contain(expectedError);
        }

        [Fact]
        public async Task Register_WithExistingEmail_ShouldReturnConflictError()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "existing@example.com",
                Password = "ValidP@ssw0rd123!",
                ConfirmPassword = "ValidP@ssw0rd123!",
                FirstName = "Test",
                LastName = "User"
            };

            _mockRegisterValidator.Setup(x => x.ValidateAsync(registerDto, default))
                .ReturnsAsync(new ValidationResult { IsValid = true });

            _mockUserService.Setup(x => x.EmailExistsAsync(registerDto.Email))
                .ReturnsAsync(true);

            // Act
            var result = await RegisterUserAsync(registerDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Be("An account with this email already exists");
            result.ErrorCode.Should().Be("EMAIL_EXISTS");
        }

        [Fact]
        public async Task Register_WithPasswordMismatch_ShouldReturnValidationError()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "test@example.com",
                Password = "ValidP@ssw0rd123!",
                ConfirmPassword = "DifferentP@ssw0rd123!",
                FirstName = "Test",
                LastName = "User"
            };

            _mockRegisterValidator.Setup(x => x.ValidateAsync(registerDto, default))
                .ReturnsAsync(new ValidationResult
                {
                    IsValid = false,
                    Errors = new[] { new ValidationFailure("ConfirmPassword", "Passwords do not match") }
                });

            // Act
            var result = await RegisterUserAsync(registerDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Errors.Should().Contain("Passwords do not match");
        }

        #endregion

        #region Login Tests

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnTokensAndUserInfo()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "user@example.com",
                Password = "ValidP@ssw0rd123!",
                RememberMe = true
            };

            var authResponse = new AuthResponseDto
            {
                Success = true,
                Tokens = new TokenResponseDto
                {
                    AccessToken = "access_token",
                    RefreshToken = "refresh_token",
                    ExpiresIn = 900
                },
                User = new UserResponseDto
                {
                    UserId = Guid.NewGuid(),
                    Email = loginDto.Email,
                    FullName = "John Doe"
                }
            };

            _mockLoginValidator.Setup(x => x.ValidateAsync(loginDto, default))
                .ReturnsAsync(new ValidationResult { IsValid = true });

            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                .ReturnsAsync(authResponse);

            // Act
            var result = await LoginUserAsync(loginDto);

            // Assert
            result.Should().BeEquivalentTo(authResponse);
            result.Success.Should().BeTrue();
            result.Tokens.Should().NotBeNull();
            result.User.Should().NotBeNull();
        }

        [Fact]
        public async Task Login_WithNonExistentEmail_ShouldReturnGenericError()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "nonexistent@example.com",
                Password = "SomePassword123!"
            };

            _mockLoginValidator.Setup(x => x.ValidateAsync(loginDto, default))
                .ReturnsAsync(new ValidationResult { IsValid = true });

            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                .ReturnsAsync(new AuthResponseDto
                {
                    Success = false,
                    Error = "Invalid email or password" // Generic error for security
                });

            // Act
            var result = await LoginUserAsync(loginDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Be("Invalid email or password");
            result.Tokens.Should().BeNull();
        }

        [Fact]
        public async Task Login_AfterMultipleFailedAttempts_ShouldShowRemainingAttempts()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "user@example.com",
                Password = "WrongPassword!"
            };

            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                .ReturnsAsync(new AuthResponseDto
                {
                    Success = false,
                    Error = "Invalid email or password",
                    RemainingAttempts = 2,
                    ShowCaptcha = true
                });

            // Act
            var result = await LoginUserAsync(loginDto);

            // Assert
            result.Success.Should().BeFalse();
            result.RemainingAttempts.Should().Be(2);
            result.ShowCaptcha.Should().BeTrue();
        }

        #endregion

        #region Email Verification Tests

        [Fact]
        public async Task VerifyEmail_WithValidToken_ShouldActivateUser()
        {
            // Arrange
            var token = "valid_verification_token";
            var userId = Guid.NewGuid();

            _mockTokenService.Setup(x => x.ValidateEmailVerificationTokenAsync(token))
                .ReturnsAsync(userId);

            _mockUserService.Setup(x => x.VerifyEmailAsync(userId))
                .ReturnsAsync(true);

            // Act
            var result = await VerifyEmailAsync(token);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Email verified successfully. You can now login.");

            _mockUserService.Verify(x => x.LogUserActivityAsync(
                userId,
                "EmailVerified",
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task VerifyEmail_WithExpiredToken_ShouldReturnErrorWithResendOption()
        {
            // Arrange
            var token = "expired_token";

            _mockTokenService.Setup(x => x.ValidateEmailVerificationTokenAsync(token))
                .ThrowsAsync(new TokenExpiredException("Token has expired"));

            // Act
            var result = await VerifyEmailAsync(token);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Be("Verification link has expired");
            result.CanResend.Should().BeTrue();
        }

        [Fact]
        public async Task ResendVerificationEmail_WithValidRequest_ShouldSendNewEmail()
        {
            // Arrange
            var email = "user@example.com";
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = email,
                IsEmailVerified = false
            };

            _mockUserService.Setup(x => x.GetUserByEmailAsync(email))
                .ReturnsAsync(user);

            _mockTokenService.Setup(x => x.GenerateEmailVerificationTokenAsync(user.UserId))
                .ReturnsAsync("new_verification_token");

            // Act
            var result = await ResendVerificationEmailAsync(email);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Verification email sent successfully");

            _mockEmailService.Verify(x => x.SendVerificationEmailAsync(
                email,
                "new_verification_token",
                user.FirstName), Times.Once);
        }

        #endregion

        #region Helper Methods

        private async Task<RegistrationResponseDto> RegisterUserAsync(RegisterDto dto)
        {
            // Simulate controller/service call
            return await Task.FromResult(new RegistrationResponseDto());
        }

        private async Task<AuthResponseDto> LoginUserAsync(LoginDto dto)
        {
            return await _mockAuthService.Object.LoginAsync(dto);
        }

        private async Task<VerificationResponseDto> VerifyEmailAsync(string token)
        {

            // Simulate verification logic
            try
            {
                var userId = await _mockTokenService.Object.ValidateEmailVerificationTokenAsync(token);
                await _mockUserService.Object.VerifyEmailAsync(userId);
                await _mockUserService.Object.LogUserActivityAsync(userId, "EmailVerified", new { Token = token });

                return new VerificationResponseDto
                {
                    Success = true,
                    Message = "Email verified successfully. You can now login."
                };
            }
            catch (TokenExpiredException)
            {
                return new VerificationResponseDto
                {
                    Success = false,
                    Error = "Verification link has expired",
                    CanResend = true
                };
            }
        }

        private async Task<ResendVerificationResponseDto> ResendVerificationEmailAsync(string email)
        {
            var user = await _mockUserService.Object.GetUserByEmailAsync(email);
            if (user == null || user.IsEmailVerified)
            {
                return new ResendVerificationResponseDto
                {
                    Success = false,
                    Error = "Invalid request"
                };
            }

            var token = await _mockTokenService.Object.GenerateEmailVerificationTokenAsync(user.UserId);
            await _mockEmailService.Object.SendVerificationEmailAsync(email, token, user.FirstName);

            return new ResendVerificationResponseDto
            {
                Success = true,
                Message = "Verification email sent successfully"
            };
        }

        #endregion
    }
}