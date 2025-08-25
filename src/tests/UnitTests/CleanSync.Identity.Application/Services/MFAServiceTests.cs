using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.DTOs.Response;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CleanSync.Identity.Application.Tests.Services
{
    /// <summary>
    /// Test suite for Multi-Factor Authentication (MFA) service
    /// </summary>
    public class MFAServiceTests
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<ITOTPService> _mockTOTPService;
        private readonly Mock<ISMSService> _mockSMSService;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly Mock<IEncryptionService> _mockEncryptionService;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly Mock<ILogger<MFAService>> _mockLogger;
        private readonly MFAService _mfaService;

        public MFAServiceTests()
        {
            _mockUserService = new Mock<IUserService>();
            _mockTOTPService = new Mock<ITOTPService>();
            _mockSMSService = new Mock<ISMSService>();
            _mockEmailService = new Mock<IEmailService>();
            _mockCacheService = new Mock<ICacheService>();
            _mockEncryptionService = new Mock<IEncryptionService>();
            _mockAuditService = new Mock<IAuditService>();
            _mockLogger = new Mock<ILogger<MFAService>>();

            _mfaService = new MFAService(
                _mockUserService.Object,
                _mockTOTPService.Object,
                _mockSMSService.Object,
                _mockEmailService.Object,
                _mockCacheService.Object,
                _mockEncryptionService.Object,
                _mockAuditService.Object,
                _mockLogger.Object
            );
        }

        #region TOTP Setup Tests

        [Fact]
        public async Task SetupTOTP_ForNewSetup_ShouldGenerateSecretAndQRCode()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                Email = "user@example.com",
                IsMfaEnabled = false
            };

            var secret = "JBSWY3DPEHPK3PXP";
            var qrCodeUri = "otpauth://totp/CleanSync:user@example.com?secret=JBSWY3DPEHPK3PXP&issuer=CleanSync";

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            _mockTOTPService.Setup(x => x.GenerateSecret())
                .Returns(secret);

            _mockTOTPService.Setup(x => x.GenerateQRCodeUri(user.Email, secret))
                .Returns(qrCodeUri);

            _mockEncryptionService.Setup(x => x.Encrypt(secret))
                .Returns("encrypted_secret");

            // Act
            var result = await _mfaService.SetupTOTPAsync(userId);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Secret.Should().Be(secret);
            result.QrCodeUri.Should().Be(qrCodeUri);
            result.ManualEntryKey.Should().Be(secret);

            // Verify temporary storage
            _mockCacheService.Verify(x => x.SetAsync(
                $"mfa:totp:setup:{userId}",
                It.Is<object>(o => o.ToString().Contains("encrypted_secret")),
                TimeSpan.FromMinutes(10)), Times.Once);
        }

        [Fact]
        public async Task SetupTOTP_WhenAlreadyEnabled_ShouldReturnError()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                IsMfaEnabled = true,
                MfaType = MFAType.TOTP.ToString()
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _mfaService.SetupTOTPAsync(userId);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Be("TOTP is already enabled for this account");
        }

        [Fact]
        public async Task VerifyTOTPSetup_WithValidCode_ShouldEnableMFA()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var verifyDto = new VerifyTOTPDto
            {
                Code = "123456"
            };

            var cachedSetup = new
            {
                EncryptedSecret = "encrypted_secret",
                SetupTime = DateTime.UtcNow.AddMinutes(-2)
            };

            _mockCacheService.Setup(x => x.GetAsync<object>($"mfa:totp:setup:{userId}"))
                .ReturnsAsync(cachedSetup);

            _mockEncryptionService.Setup(x => x.Decrypt("encrypted_secret"))
                .Returns("JBSWY3DPEHPK3PXP");

            _mockTOTPService.Setup(x => x.ValidateCode("JBSWY3DPEHPK3PXP", verifyDto.Code))
                .Returns(true);

            var backupCodes = GenerateBackupCodes();
            _mockTOTPService.Setup(x => x.GenerateBackupCodes())
                .Returns(backupCodes);

            // Act
            var result = await _mfaService.VerifyTOTPSetupAsync(userId, verifyDto);

            // Assert
            result.Success.Should().BeTrue();
            result.MfaEnabled.Should().BeTrue();
            result.BackupCodes.Should().BeEquivalentTo(backupCodes);

            // Verify MFA was enabled
            _mockUserService.Verify(x => x.EnableMFAAsync(
                userId,
                MFAType.TOTP,
                "encrypted_secret"), Times.Once);

            // Verify backup codes were stored
            _mockUserService.Verify(x => x.StoreBackupCodesAsync(
                userId,
                It.IsAny<List<string>>()), Times.Once);

            // Verify cache was cleared
            _mockCacheService.Verify(x => x.RemoveAsync($"mfa:totp:setup:{userId}"), Times.Once);
        }

        [Fact]
        public async Task VerifyTOTPSetup_WithInvalidCode_ShouldReturnError()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var verifyDto = new VerifyTOTPDto
            {
                Code = "999999"
            };

            var cachedSetup = new
            {
                EncryptedSecret = "encrypted_secret",
                SetupTime = DateTime.UtcNow.AddMinutes(-2)
            };

            _mockCacheService.Setup(x => x.GetAsync<object>($"mfa:totp:setup:{userId}"))
                .ReturnsAsync(cachedSetup);

            _mockEncryptionService.Setup(x => x.Decrypt("encrypted_secret"))
                .Returns("JBSWY3DPEHPK3PXP");

            _mockTOTPService.Setup(x => x.ValidateCode("JBSWY3DPEHPK3PXP", verifyDto.Code))
                .Returns(false);

            // Act
            var result = await _mfaService.VerifyTOTPSetupAsync(userId, verifyDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Be("Invalid code. Please try again.");
            result.MfaEnabled.Should().BeFalse();

            // Verify MFA was not enabled
            _mockUserService.Verify(x => x.EnableMFAAsync(
                It.IsAny<Guid>(),
                It.IsAny<MFAType>(),
                It.IsAny<string>()), Times.Never);
        }

        #endregion

        #region SMS MFA Tests

        [Fact]
        public async Task SetupSMS_WithValidPhone_ShouldSendVerificationCode()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var setupDto = new SetupSMSMFADto
            {
                PhoneNumber = "+1234567890"
            };

            var user = new User
            {
                UserId = userId,
                Email = "user@example.com",
                IsMfaEnabled = false
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            _mockSMSService.Setup(x => x.ValidatePhoneNumber(setupDto.PhoneNumber))
                .Returns(true);

            var verificationCode = "567890";
            _mockTOTPService.Setup(x => x.GenerateNumericCode(6))
                .Returns(verificationCode);

            // Act
            var result = await _mfaService.SetupSMSAsync(userId, setupDto);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Contain("Verification code sent");
            result.PhoneNumberMasked.Should().Be("******7890");

            // Verify SMS was sent
            _mockSMSService.Verify(x => x.SendSMSAsync(
                setupDto.PhoneNumber,
                It.Is<string>(msg => msg.Contains(verificationCode))), Times.Once);

            // Verify code was cached
            _mockCacheService.Verify(x => x.SetAsync(
                $"mfa:sms:verify:{userId}",
                It.IsAny<object>(),
                TimeSpan.FromMinutes(5)), Times.Once);
        }

        [Fact]
        public async Task VerifySMSSetup_WithValidCode_ShouldEnableSMSMFA()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var verifyDto = new VerifySMSCodeDto
            {
                Code = "567890"
            };

            var cachedData = new
            {
                Code = "567890",
                PhoneNumber = "+1234567890",
                Attempts = 0
            };

            _mockCacheService.Setup(x => x.GetAsync<object>($"mfa:sms:verify:{userId}"))
                .ReturnsAsync(cachedData);

            // Act
            var result = await _mfaService.VerifySMSSetupAsync(userId, verifyDto);

            // Assert
            result.Success.Should().BeTrue();
            result.MfaEnabled.Should().BeTrue();

            // Verify phone number was updated and MFA enabled
            _mockUserService.Verify(x => x.UpdatePhoneNumberAsync(userId, "+1234567890"), Times.Once);
            _mockUserService.Verify(x => x.EnableMFAAsync(userId, MFAType.SMS, null), Times.Once);
        }

        [Fact]
        public async Task VerifySMSSetup_WithTooManyAttempts_ShouldLockVerification()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var verifyDto = new VerifySMSCodeDto
            {
                Code = "999999"
            };

            var cachedData = new
            {
                Code = "567890",
                PhoneNumber = "+1234567890",
                Attempts = 4 // One more will lock
            };

            _mockCacheService.Setup(x => x.GetAsync<object>($"mfa:sms:verify:{userId}"))
                .ReturnsAsync(cachedData);

            // Act
            var result = await _mfaService.VerifySMSSetupAsync(userId, verifyDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Too many failed attempts");
            result.Locked.Should().BeTrue();

            // Verify cache was cleared
            _mockCacheService.Verify(x => x.RemoveAsync($"mfa:sms:verify:{userId}"), Times.Once);
        }

        #endregion

        #region MFA Verification Tests

        [Fact]
        public async Task VerifyMFA_WithValidTOTPCode_ShouldSucceed()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var mfaDto = new VerifyMFADto
            {
                Code = "123456",
                MfaToken = "challenge_token"
            };

            var user = new User
            {
                UserId = userId,
                IsMfaEnabled = true,
                MfaType = MFAType.TOTP.ToString(),
                MfaSecret = "encrypted_secret"
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            _mockEncryptionService.Setup(x => x.Decrypt("encrypted_secret"))
                .Returns("JBSWY3DPEHPK3PXP");

            _mockTOTPService.Setup(x => x.ValidateCode("JBSWY3DPEHPK3PXP", mfaDto.Code))
                .Returns(true);

            // Act
            var result = await _mfaService.VerifyMFAAsync(userId, mfaDto);

            // Assert
            result.Success.Should().BeTrue();
            result.Verified.Should().BeTrue();

            // Verify audit log
            _mockAuditService.Verify(x => x.LogMFAEventAsync(
                userId,
                "MFA_Verification_Success",
                MFAType.TOTP), Times.Once);
        }

        [Fact]
        public async Task VerifyMFA_WithValidBackupCode_ShouldSucceedAndMarkAsUsed()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var mfaDto = new VerifyMFADto
            {
                Code = "BACKUP-1234-5678",
                MfaToken = "challenge_token",
                IsBackupCode = true
            };

            var user = new User
            {
                UserId = userId,
                IsMfaEnabled = true,
                MfaType = MFAType.TOTP.ToString()
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            _mockUserService.Setup(x => x.ValidateBackupCodeAsync(userId, mfaDto.Code))
                .ReturnsAsync(true);

            // Act
            var result = await _mfaService.VerifyMFAAsync(userId, mfaDto);

            // Assert
            result.Success.Should().BeTrue();
            result.Verified.Should().BeTrue();
            result.BackupCodesRemaining.Should().BeGreaterThan(0);
            // Verify backup code was marked as used
            _mockUserService.Verify(x => x.MarkBackupCodeAsUsedAsync(userId, mfaDto.Code), Times.Once);

            // Verify warning for low backup codes
            if (result.BackupCodesRemaining <= 3)
            {
                result.Warning.Should().Contain("backup codes remaining");
            }
        }

        [Fact]
        public async Task VerifyMFA_WithRateLimiting_ShouldBlockAfterMaxAttempts()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var mfaDto = new VerifyMFADto
            {
                Code = "999999",
                MfaToken = "challenge_token"
            };

            var user = new User
            {
                UserId = userId,
                IsMfaEnabled = true,
                MfaType = MFAType.TOTP.ToString(),
                MfaSecret = "encrypted_secret"
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            _mockCacheService.Setup(x => x.GetAsync<int>($"mfa:attempts:{userId}"))
                .ReturnsAsync(4); // One more will trigger lockout

            // Act
            var result = await _mfaService.VerifyMFAAsync(userId, mfaDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Too many failed attempts");
            result.LockedUntil.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(15), TimeSpan.FromSeconds(5));

            // Verify lockout was set
            _mockCacheService.Verify(x => x.SetAsync(
                $"mfa:lockout:{userId}",
                It.IsAny<object>(),
                TimeSpan.FromMinutes(15)), Times.Once);
        }

        #endregion

        #region Email MFA Tests

        [Fact]
        public async Task SendEmailMFACode_ShouldGenerateAndSendCode()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                Email = "user@example.com",
                IsMfaEnabled = true,
                MfaType = MFAType.Email.ToString()
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            var code = "456789";
            _mockTOTPService.Setup(x => x.GenerateNumericCode(6))
                .Returns(code);

            // Act
            var result = await _mfaService.SendEmailMFACodeAsync(userId);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Contain("Code sent to");
            result.EmailMasked.Should().Be("u***@example.com");

            // Verify email was sent
            _mockEmailService.Verify(x => x.SendMFACodeEmailAsync(
                user.Email,
                code,
                user.FirstName), Times.Once);

            // Verify code was cached
            _mockCacheService.Verify(x => x.SetAsync(
                $"mfa:email:code:{userId}",
                It.Is<object>(o => o.ToString().Contains(code)),
                TimeSpan.FromMinutes(5)), Times.Once);
        }

        #endregion

        #region MFA Management Tests

        [Fact]
        public async Task DisableMFA_WithValidVerification_ShouldDisableMFA()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var disableDto = new DisableMFADto
            {
                Password = "CurrentPassword123!",
                VerificationCode = "123456"
            };

            var user = new User
            {
                UserId = userId,
                IsMfaEnabled = true,
                MfaType = MFAType.TOTP.ToString(),
                MfaSecret = "encrypted_secret",
                PasswordHash = "hashed_password"
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            _mockUserService.Setup(x => x.ValidatePasswordAsync(userId, disableDto.Password))
                .ReturnsAsync(true);

            _mockEncryptionService.Setup(x => x.Decrypt("encrypted_secret"))
                .Returns("JBSWY3DPEHPK3PXP");

            _mockTOTPService.Setup(x => x.ValidateCode("JBSWY3DPEHPK3PXP", disableDto.VerificationCode))
                .Returns(true);

            // Act
            var result = await _mfaService.DisableMFAAsync(userId, disableDto);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Multi-factor authentication has been disabled");

            // Verify MFA was disabled
            _mockUserService.Verify(x => x.DisableMFAAsync(userId), Times.Once);

            // Verify audit log
            _mockAuditService.Verify(x => x.LogMFAEventAsync(
                userId,
                "MFA_Disabled",
                It.IsAny<MFAType>()), Times.Once);
        }

        [Fact]
        public async Task RegenerateBackupCodes_ShouldGenerateNewCodes()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                IsMfaEnabled = true
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            var newBackupCodes = GenerateBackupCodes();
            _mockTOTPService.Setup(x => x.GenerateBackupCodes())
                .Returns(newBackupCodes);

            // Act
            var result = await _mfaService.RegenerateBackupCodesAsync(userId);

            // Assert
            result.Success.Should().BeTrue();
            result.BackupCodes.Should().BeEquivalentTo(newBackupCodes);

            // Verify old codes were invalidated and new ones stored
            _mockUserService.Verify(x => x.InvalidateAllBackupCodesAsync(userId), Times.Once);
            _mockUserService.Verify(x => x.StoreBackupCodesAsync(userId, newBackupCodes), Times.Once);
        }

        [Fact]
        public async Task GetMFAStatus_ShouldReturnCurrentConfiguration()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                UserId = userId,
                IsMfaEnabled = true,
                MfaType = MFAType.TOTP.ToString(),
                PhoneNumber = "+1234567890"
            };

            _mockUserService.Setup(x => x.GetUserByIdAsync(userId))
                .ReturnsAsync(user);

            _mockUserService.Setup(x => x.GetBackupCodesCountAsync(userId))
                .ReturnsAsync(8);

            // Act
            var result = await _mfaService.GetMFAStatusAsync(userId);

            // Assert
            result.Should().NotBeNull();
            result.IsEnabled.Should().BeTrue();
            result.Type.Should().Be(MFAType.TOTP.ToString());
            result.BackupCodesRemaining.Should().Be(8);
            result.PhoneNumberVerified.Should().BeTrue();
            result.AvailableMethods.Should().Contain(new[] { "TOTP", "SMS", "Email" });
        }

        #endregion

        #region Helper Methods

        private List<string> GenerateBackupCodes()
        {
            return new List<string>
            {
                "BACKUP-1234-5678",
                "BACKUP-2345-6789",
                "BACKUP-3456-7890",
                "BACKUP-4567-8901",
                "BACKUP-5678-9012",
                "BACKUP-6789-0123",
                "BACKUP-7890-1234",
                "BACKUP-8901-2345",
                "BACKUP-9012-3456",
                "BACKUP-0123-4567"
            };
        }

        #endregion
    }
}