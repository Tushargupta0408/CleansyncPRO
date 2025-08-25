using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.DTOs.Response;
using CleanSync.Identity.Application.Interfaces;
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
    /// Test suite for User Service covering user management operations
    /// </summary>
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly Mock<ISMSService> _mockSMSService;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly Mock<IValidator<User>> _mockUserValidator;
        private readonly Mock<ILogger<UserService>> _mockLogger;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _mockEmailService = new Mock<IEmailService>();
            _mockSMSService = new Mock<ISMSService>();
            _mockAuditService = new Mock<IAuditService>();
            _mockCacheService = new Mock<ICacheService>();
            _mockUserValidator = new Mock<IValidator<User>>();
            _mockLogger = new Mock<ILogger<UserService>>();

            _userService = new UserService(
                _mockUserRepository.Object,
                _mockPasswordHasher.Object,
                _mockEmailService.Object,
                _mockSMSService.Object,
                _mockAuditService.Object,
                _mockCacheService.Object,
                _mockUserValidator.Object,
                _mockLogger.Object
            );
        }

        #region User Creation Tests

        [Fact]
        public async Task CreateUser_WithValidData_ShouldCreateSuccessfully()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "newuser@example.com",
                Password = "SecureP@ssw0rd!",
                FirstName = "John",
                LastName = "Doe",
                PhoneNumber = "+1234567890"
            };

            _mockUserRepository.Setup(x => x.GetByEmailAsync(registerDto.Email))
                .ReturnsAsync((User)null);

            _mockPasswordHasher.Setup(x => x.HashPassword(registerDto.Password))
                .Returns("hashed_password_bcrypt_12");

            _mockUserValidator.Setup(x => x.ValidateAsync(It.IsAny<User>(), default))
                .ReturnsAsync(new ValidationResult { IsValid = true });

            var expectedUser = new User
            {
                UserId = Guid.NewGuid(),
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                CreatedAt = DateTime.UtcNow
            };

            _mockUserRepository.Setup(x => x.CreateAsync(It.IsAny<User>()))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _userService.CreateUserAsync(registerDto);

            // Assert
            result.Should().NotBeNull();
            result.UserId.Should().NotBe(Guid.Empty);
            result.Email.Should().Be(registerDto.Email);
            result.IsEmailVerified.Should().BeFalse();

            _mockUserRepository.Verify(x => x.CreateAsync(It.Is<User>(u =>
                u.Email == registerDto.Email &&
                u.PasswordHash == "hashed_password_bcrypt_12" &&
                u.IsEmailVerified == false &&
                u.Status == "Active"
            )), Times.Once);

            _mockAuditService.Verify(x => x.LogUserActivityAsync(
                expectedUser.UserId,
                "UserCreated",
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task CreateUser_WithExistingEmail_ShouldThrowException()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "existing@example.com",
                Password = "SecureP@ssw0rd!",
                FirstName = "John",
                LastName = "Doe"
            };

            var existingUser = new User { Email = registerDto.Email };

            _mockUserRepository.Setup(x => x.GetByEmailAsync(registerDto.Email))
                .ReturnsAsync(existingUser);

            // Act & Assert
            await Assert.ThrowsAsync<DomainException>(
                () => _userService.CreateUserAsync(registerDto));

            _mockUserRepository.Verify(x => x.CreateAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task CreateUser_WithInvalidPhoneNumber_ShouldThrowValidationException()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "user@example.com",
                Password = "SecureP@ssw0rd!",
                FirstName = "John",
                LastName = "Doe",
                PhoneNumber = "invalid-phone"
            };

            _mockUserRepository.Setup(x => x.GetByEmailAsync(registerDto.Email))
                .ReturnsAsync((User)null);

            _mockUserValidator.Setup(x => x.ValidateAsync(It.IsAny<User>(), default))
                .ReturnsAsync(new ValidationResult
                {
                    IsValid = false,
                    Errors = new List<ValidationFailure>
                    {
                        new ValidationFailure("PhoneNumber", "Invalid phone number format")
                    }
                });

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _userService.CreateUserAsync(registerDto));

            exception.Errors.Should().Contain(e => e.Contains("Invalid phone number"));
        }

        #endregion

        #region User Retrieval Tests

        [Fact]
        public async Task GetUserById_WithExistingUser_ShouldReturnUser()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var expectedUser = new User
            {
                UserId = userId,
                Email = "user@example.com",
                FirstName = "John",
                LastName = "Doe"
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _userService.GetUserByIdAsync(userId);

            // Assert
            result.Should().NotBeNull();
            result.UserId.Should().Be(userId);
            result.Email.Should().Be(expectedUser.Email);
        }

        [Fact]
        public async Task GetUserById_WithNonExistentUser_ShouldReturnNull()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync((User)null);

            // Act
            var result = await _userService.GetUserByIdAsync(userId);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetUserByEmail_WithCachedResult_ShouldReturnFromCache()
        {
            // Arrange
            var email = "cached@example.com";
            var cachedUser = new User
            {
                UserId = Guid.NewGuid(),
                Email = email
            };

            _mockCacheService.Setup(x => x.GetAsync<User>($"user:email:{email}"))
                .ReturnsAsync(cachedUser);

            // Act
            var result = await _userService.GetUserByEmailAsync(email);

            // Assert
            result.Should().Be(cachedUser);
            _mockUserRepository.Verify(x => x.GetByEmailAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetUserByEmail_WithoutCache_ShouldQueryAndCache()
        {
            // Arrange
            var email = "user@example.com";
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = email
            };

            _mockCacheService.Setup(x => x.GetAsync<User>($"user:email:{email}"))
                .ReturnsAsync((User)null);

            _mockUserRepository.Setup(x => x.GetByEmailAsync(email))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.GetUserByEmailAsync(email);

            // Assert
            result.Should().Be(user);

            _mockCacheService.Verify(x => x.SetAsync(
                $"user:email:{email}",
                user,
                TimeSpan.FromMinutes(5)), Times.Once);
        }

        #endregion

        #region Email Verification Tests

        [Fact]
        public async Task VerifyEmail_WithValidUser_ShouldUpdateStatus()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                Email = "user@example.com",
                IsEmailVerified = false
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.VerifyEmailAsync(userId);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.UserId == userId &&
                u.IsEmailVerified == true
            )), Times.Once);

            _mockAuditService.Verify(x => x.LogUserActivityAsync(
                userId,
                "EmailVerified",
                It.IsAny<object>()), Times.Once);

            // Verify cache invalidation
            _mockCacheService.Verify(x => x.RemoveAsync($"user:email:{user.Email}"), Times.Once);
        }

        [Fact]
        public async Task VerifyEmail_AlreadyVerified_ShouldReturnTrue()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                IsEmailVerified = true
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.VerifyEmailAsync(userId);

            // Assert
            result.Should().BeTrue();
            _mockUserRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        }

        #endregion

        #region Password Management Tests

        [Fact]
        public async Task UpdatePassword_WithValidCurrentPassword_ShouldUpdateSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var currentPassword = "CurrentP@ssw0rd!";
            var newPassword = "NewSecureP@ssw0rd!";

            var user = new User
            {
                UserId = userId,
                PasswordHash = "current_password_hash"
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.VerifyPassword(user.PasswordHash, currentPassword))
                .Returns(true);

            _mockPasswordHasher.Setup(x => x.HashPassword(newPassword))
                .Returns("new_password_hash");

            _mockUserRepository.Setup(x => x.IsPasswordInHistoryAsync(userId, It.IsAny<string>()))
                .ReturnsAsync(false);

            // Act
            var result = await _userService.UpdatePasswordAsync(userId, currentPassword, newPassword);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.PasswordHash == "new_password_hash"
            )), Times.Once);

            _mockUserRepository.Verify(x => x.AddPasswordToHistoryAsync(
                userId,
                "new_password_hash"), Times.Once);

            _mockAuditService.Verify(x => x.LogSecurityEventAsync(
                userId,
                "PasswordChanged",
                It.IsAny<object>()), Times.Once);

            // Verify all sessions are terminated
            _mockCacheService.Verify(x => x.RemoveByPrefixAsync($"session:{userId}:"), Times.Once);
        }

        [Fact]
        public async Task UpdatePassword_WithPasswordInHistory_ShouldThrowException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var currentPassword = "CurrentP@ssw0rd!";
            var newPassword = "OldP@ssw0rd!"; // Used before

            var user = new User
            {
                UserId = userId,
                PasswordHash = "current_password_hash"
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.VerifyPassword(user.PasswordHash, currentPassword))
                .Returns(true);

            _mockPasswordHasher.Setup(x => x.HashPassword(newPassword))
                .Returns("old_password_hash");

            _mockUserRepository.Setup(x => x.IsPasswordInHistoryAsync(userId, "old_password_hash"))
                .ReturnsAsync(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<DomainException>(
                () => _userService.UpdatePasswordAsync(userId, currentPassword, newPassword));

            exception.Message.Should().Contain("recently used");
        }

        [Fact]
        public async Task ValidatePassword_WithValidPassword_ShouldReturnTrue()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var password = "ValidP@ssw0rd!";

            var user = new User
            {
                UserId = userId,
                PasswordHash = "hashed_password"
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.VerifyPassword(user.PasswordHash, password))
                .Returns(true);

            // Act
            var result = await _userService.ValidatePasswordAsync(userId, password);

            // Assert
            result.Should().BeTrue();
        }

        #endregion

        #region Account Locking Tests

        [Fact]
        public async Task IncrementFailedLoginAttempts_ShouldIncrementCounter()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                FailedLoginAttempts = 2
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            await _userService.IncrementFailedLoginAttemptsAsync(userId);

            // Assert
            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.FailedLoginAttempts == 3
            )), Times.Once);
        }

        [Fact]
        public async Task LockAccount_ShouldSetLockStatus()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var lockDuration = TimeSpan.FromMinutes(30);

            var user = new User
            {
                UserId = userId,
                Email = "user@example.com",
                IsLocked = false
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.LockAccountAsync(userId, lockDuration);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.IsLocked == true &&
                u.LockedUntil != null &&
                u.LockedUntil.Value > DateTime.UtcNow
            )), Times.Once);

            _mockEmailService.Verify(x => x.SendAccountLockedEmailAsync(
                user.Email,
                It.IsAny<DateTime>()), Times.Once);

            _mockAuditService.Verify(x => x.LogSecurityEventAsync(
                userId,
                "AccountLocked",
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task UnlockAccount_ShouldClearLockStatus()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                IsLocked = true,
                LockedUntil = DateTime.UtcNow.AddMinutes(30),
                FailedLoginAttempts = 5
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.UnlockAccountAsync(userId);

            // Assert
            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.IsLocked == false &&
                u.LockedUntil == null &&
                u.FailedLoginAttempts == 0
            )), Times.Once);

            _mockAuditService.Verify(x => x.LogSecurityEventAsync(
                userId,
                "AccountUnlocked",
                It.IsAny<object>()), Times.Once);
        }

        #endregion

        #region Profile Update Tests

        [Fact]
        public async Task UpdateProfile_WithValidData_ShouldUpdateSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var updateDto = new UpdateProfileDto
            {
                FirstName = "Updated",
                LastName = "Name",
                PhoneNumber = "+9876543210",
                DateOfBirth = new DateTime(1990, 1, 1),
                Bio = "Updated bio"
            };

            var user = new User
            {
                UserId = userId,
                Email = "user@example.com",
                FirstName = "Old",
                LastName = "Name"
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _mockUserValidator.Setup(x => x.ValidateAsync(It.IsAny<User>(), default))
                .ReturnsAsync(new ValidationResult { IsValid = true });

            // Act
            var result = await _userService.UpdateProfileAsync(userId, updateDto);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.FirstName == updateDto.FirstName &&
                u.LastName == updateDto.LastName &&
                u.PhoneNumber == updateDto.PhoneNumber
            )), Times.Once);

            // Verify cache invalidation
            _mockCacheService.Verify(x => x.RemoveAsync($"user:email:{user.Email}"), Times.Once);
            _mockCacheService.Verify(x => x.RemoveAsync($"user:id:{userId}"), Times.Once);
        }

        [Fact]
        public async Task UpdatePhoneNumber_ShouldRequireVerification()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var newPhoneNumber = "+1234567890";

            var user = new User
            {
                UserId = userId,
                PhoneNumber = "+9876543210",
                IsPhoneVerified = true
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.UpdatePhoneNumberAsync(userId, newPhoneNumber);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.PhoneNumber == newPhoneNumber &&
                u.IsPhoneVerified == false
            )), Times.Once);

            _mockSMSService.Verify(x => x.SendVerificationSMSAsync(
                newPhoneNumber,
                It.IsAny<string>()), Times.Once);
        }

        #endregion

        #region User Deletion Tests

        [Fact]
        public async Task DeleteUser_WithActiveUser_ShouldSoftDelete()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                Email = "user@example.com",
                Status = "Active"
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.DeleteUserAsync(userId);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.Status == "Deleted" &&
                u.DeletedAt != null
            )), Times.Once);

            // Verify related data cleanup
            _mockCacheService.Verify(x => x.RemoveByPrefixAsync($"user:"), Times.Once);
            _mockCacheService.Verify(x => x.RemoveByPrefixAsync($"session:{userId}:"), Times.Once);
            _mockCacheService.Verify(x => x.RemoveByPrefixAsync($"permission:{userId}:"), Times.Once);

            _mockAuditService.Verify(x => x.LogUserActivityAsync(
                userId,
                "UserDeleted",
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task DeleteUser_WithNonExistentUser_ShouldReturnFalse()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync((User)null);

            // Act
            var result = await _userService.DeleteUserAsync(userId);

            // Assert
            result.Should().BeFalse();
            _mockUserRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        }

        #endregion

        #region Backup Codes Tests

        [Fact]
        public async Task StoreBackupCodes_ShouldHashAndStore()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var backupCodes = new List<string>
            {
                "BACKUP-1234-5678",
                "BACKUP-2345-6789",
                "BACKUP-3456-7890"
            };

            var user = new User { UserId = userId };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _mockPasswordHasher.Setup(x => x.HashPassword(It.IsAny<string>()))
                .Returns<string>(code => $"hashed_{code}");

            // Act
            var result = await _userService.StoreBackupCodesAsync(userId, backupCodes);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.StoreBackupCodesAsync(
                userId,
                It.Is<List<BackupCode>>(codes =>
                    codes.Count == 3 &&
                    codes.All(c => c.CodeHash.StartsWith("hashed_") && !c.IsUsed)
                )), Times.Once);
        }

        [Fact]
        public async Task ValidateBackupCode_WithValidCode_ShouldReturnTrue()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var backupCode = "BACKUP-1234-5678";

            var storedCodes = new List<BackupCode>
            {
                new BackupCode
                {
                    CodeHash = "hashed_code_1",
                    IsUsed = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new BackupCode
                {
                    CodeHash = "hashed_code_2",
                    IsUsed = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                }
            };

            _mockUserRepository.Setup(x => x.GetBackupCodesAsync(userId))
                .ReturnsAsync(storedCodes);

            _mockPasswordHasher.Setup(x => x.VerifyPassword("hashed_code_1", backupCode))
                .Returns(true);

            // Act
            var result = await _userService.ValidateBackupCodeAsync(userId, backupCode);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task MarkBackupCodeAsUsed_ShouldUpdateCode()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var backupCode = "BACKUP-1234-5678";

            var storedCode = new BackupCode
            {
                Id = Guid.NewGuid(),
                CodeHash = "hashed_code",
                IsUsed = false
            };

            _mockUserRepository.Setup(x => x.GetBackupCodesAsync(userId))
                .ReturnsAsync(new List<BackupCode> { storedCode });

            _mockPasswordHasher.Setup(x => x.VerifyPassword(storedCode.CodeHash, backupCode))
                .Returns(true);

            // Act
            var result = await _userService.MarkBackupCodeAsUsedAsync(userId, backupCode);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateBackupCodeAsync(
                userId,
                It.Is<BackupCode>(c =>
                    c.Id == storedCode.Id &&
                    c.IsUsed == true &&
                    c.UsedAt != null
                )), Times.Once);
        }

        #endregion

        #region User Search and Listing Tests

        [Fact]
        public async Task SearchUsers_WithCriteria_ShouldReturnFilteredResults()
        {
            // Arrange
            var searchCriteria = new UserSearchCriteria
            {
                SearchTerm = "john",
                Role = "Customer",
                IsVerified = true,
                PageNumber = 1,
                PageSize = 10
            };

            var users = new List<User>
            {
                new User { FirstName = "John", LastName = "Doe", Email = "john@example.com" },
                new User { FirstName = "Johnny", LastName = "Smith", Email = "johnny@example.com" }
            };

            _mockUserRepository.Setup(x => x.SearchUsersAsync(searchCriteria))
                .ReturnsAsync(new PagedResult<User>
                {
                    Items = users,
                    TotalCount = 2,
                    PageNumber = 1,
                    PageSize = 10
                });

            // Act
            var result = await _userService.SearchUsersAsync(searchCriteria);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(2);
            result.TotalCount.Should().Be(2);
        }

        [Fact]
        public async Task GetUsersByRole_ShouldReturnUsersWithSpecificRole()
        {
            // Arrange
            var roleId = Guid.NewGuid();
            var users = new List<User>
            {
                new User { UserId = Guid.NewGuid(), Email = "user1@example.com" },
                new User { UserId = Guid.NewGuid(), Email = "user2@example.com" }
            };

            _mockUserRepository.Setup(x => x.GetUsersByRoleAsync(roleId))
                .ReturnsAsync(users);

            // Act
            var result = await _userService.GetUsersByRoleAsync(roleId);

            // Assert
            result.Should().HaveCount(2);
            result.Should().BeEquivalentTo(users);
        }

        #endregion

        #region User Activity and Analytics Tests

        [Fact]
        public async Task GetUserActivitySummary_ShouldReturnDetailedMetrics()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var dateFrom = DateTime.UtcNow.AddDays(-30);
            var dateTo = DateTime.UtcNow;

            var activities = new List<UserActivity>
            {
                new UserActivity { Action = "Login", Timestamp = DateTime.UtcNow.AddDays(-5) },
                new UserActivity { Action = "Login", Timestamp = DateTime.UtcNow.AddDays(-3) },
                new UserActivity { Action = "ProfileUpdate", Timestamp = DateTime.UtcNow.AddDays(-2) },
                new UserActivity { Action = "PasswordChange", Timestamp = DateTime.UtcNow.AddDays(-1) }
            };

            _mockUserRepository.Setup(x => x.GetUserActivitiesAsync(userId, dateFrom, dateTo))
                .ReturnsAsync(activities);

            // Act
            var result = await _userService.GetUserActivitySummaryAsync(userId, dateFrom, dateTo);

            // Assert
            result.Should().NotBeNull();
            result.TotalActivities.Should().Be(4);
            result.LoginCount.Should().Be(2);
            result.LastLoginDate.Should().BeCloseTo(DateTime.UtcNow.AddDays(-3), TimeSpan.FromSeconds(5));
            result.ActivityBreakdown.Should().ContainKey("Login");
            result.ActivityBreakdown["Login"].Should().Be(2);
        }

        [Fact]
        public async Task UpdateLastLogin_ShouldUpdateTimestamp()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                LastLoginAt = DateTime.UtcNow.AddDays(-1)
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            await _userService.UpdateLastLoginAsync(userId);

            // Assert
            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.LastLoginAt != null &&
                u.LastLoginAt.Value > user.LastLoginAt
            )), Times.Once);
        }

        #endregion

        #region Phone Number Verification Tests

        [Fact]
        public async Task SendPhoneVerification_ShouldGenerateAndSendCode()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                PhoneNumber = "+1234567890",
                IsPhoneVerified = false
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.SendPhoneVerificationAsync(userId);

            // Assert
            result.Should().BeTrue();

            _mockSMSService.Verify(x => x.SendVerificationSMSAsync(
                user.PhoneNumber,
                It.Is<string>(code => code.Length == 6)
            ), Times.Once);

            _mockCacheService.Verify(x => x.SetAsync(
                $"phone:verify:{userId}",
                It.IsAny<object>(),
                TimeSpan.FromMinutes(5)
            ), Times.Once);
        }

        [Fact]
        public async Task VerifyPhoneNumber_WithValidCode_ShouldUpdateStatus()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var verificationCode = "123456";

            var user = new User
            {
                UserId = userId,
                PhoneNumber = "+1234567890",
                IsPhoneVerified = false
            };

            var cachedData = new
            {
                Code = verificationCode,
                PhoneNumber = user.PhoneNumber,
                Attempts = 0
            };

            _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _mockCacheService.Setup(x => x.GetAsync<object>($"phone:verify:{userId}"))
                .ReturnsAsync(cachedData);

            // Act
            var result = await _userService.VerifyPhoneNumberAsync(userId, verificationCode);

            // Assert
            result.Should().BeTrue();

            _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
                u.IsPhoneVerified == true
            )), Times.Once);

            _mockCacheService.Verify(x => x.RemoveAsync($"phone:verify:{userId}"), Times.Once);
        }

        #endregion
    }
}