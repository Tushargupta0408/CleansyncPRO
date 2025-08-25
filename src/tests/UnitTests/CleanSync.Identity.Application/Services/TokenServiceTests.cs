using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using CleanSync.Identity.Application.DTOs.Response;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Moq;
using Xunit;

namespace CleanSync.Identity.Application.Tests.Services
{
    /// <summary>
    /// Test suite for JWT Token Service
    /// </summary>
    public class TokenServiceTests
    {
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<IRefreshTokenRepository> _mockRefreshTokenRepository;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly Mock<ILogger<TokenService>> _mockLogger;
        private readonly TokenService _tokenService;
        private readonly JwtSecurityTokenHandler _tokenHandler;

        public TokenServiceTests()
        {
            _mockConfiguration = new Mock<IConfiguration>();
            _mockRefreshTokenRepository = new Mock<IRefreshTokenRepository>();
            _mockCacheService = new Mock<ICacheService>();
            _mockLogger = new Mock<ILogger<TokenService>>();
            _tokenHandler = new JwtSecurityTokenHandler();

            // Setup JWT configuration
            _mockConfiguration.Setup(x => x["JWT:Secret"]).Returns("ThisIsAVerySecureSecretKeyForTestingPurposes12345!");
            _mockConfiguration.Setup(x => x["JWT:Issuer"]).Returns("CleanSync.Test");
            _mockConfiguration.Setup(x => x["JWT:Audience"]).Returns("CleanSync.Test.Users");
            _mockConfiguration.Setup(x => x["JWT:AccessTokenExpiration"]).Returns("15"); // minutes
            _mockConfiguration.Setup(x => x["JWT:RefreshTokenExpiration"]).Returns("7"); // days

            _tokenService = new TokenService(
                _mockConfiguration.Object,
                _mockRefreshTokenRepository.Object,
                _mockCacheService.Object,
                _mockLogger.Object
            );
        }

        #region Access Token Tests

        [Fact]
        public async Task GenerateAccessToken_WithValidUser_ShouldGenerateValidJWT()
        {
            // Arrange
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = "test@example.com",
                FirstName = "John",
                LastName = "Doe"
            };

            var roles = new List<string> { "Customer", "Premium" };

            // Act
            var token = await _tokenService.GenerateAccessTokenAsync(user, roles);

            // Assert
            token.Should().NotBeNullOrEmpty();

            // Validate token structure
            var validationParameters = GetValidationParameters();
            var principal = _tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

            principal.Should().NotBeNull();
            validatedToken.Should().BeOfType<JwtSecurityToken>();

            // Verify claims
            principal.FindFirst(ClaimTypes.NameIdentifier)?.Value.Should().Be(user.UserId.ToString());
            principal.FindFirst(ClaimTypes.Email)?.Value.Should().Be(user.Email);
            principal.FindFirst(ClaimTypes.Name)?.Value.Should().Be($"{user.FirstName} {user.LastName}");
            principal.FindAll(ClaimTypes.Role).Should().HaveCount(2);
        }

        [Fact]
        public async Task GenerateAccessToken_WithCustomClaims_ShouldIncludeAllClaims()
        {
            // Arrange
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = "test@example.com"
            };

            var customClaims = new Dictionary<string, string>
            {
                { "Department", "Engineering" },
                { "Permission", "Admin" },
                { "TenantId", "tenant123" }
            };

            // Act
            var token = await _tokenService.GenerateAccessTokenAsync(user, new List<string>(), customClaims);

            // Assert
            var principal = _tokenHandler.ValidateToken(token, GetValidationParameters(), out _);

            principal.FindFirst("Department")?.Value.Should().Be("Engineering");
            principal.FindFirst("Permission")?.Value.Should().Be("Admin");
            principal.FindFirst("TenantId")?.Value.Should().Be("tenant123");
        }

        [Fact]
        public async Task ValidateAccessToken_WithValidToken_ShouldReturnPrincipal()
        {
            // Arrange
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = "test@example.com"
            };

            var token = await _tokenService.GenerateAccessTokenAsync(user, new List<string>());
            // Act
            var result = await _tokenService.ValidateAccessTokenAsync(token);

            // Assert
            result.Should().NotBeNull();
            result.IsValid.Should().BeTrue();
            result.Principal.Should().NotBeNull();
            result.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value.Should().Be(user.UserId.ToString());
        }

        [Fact]
        public async Task ValidateAccessToken_WithExpiredToken_ShouldReturnInvalid()
        {
            // Arrange
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = "test@example.com"
            };

            // Generate token with immediate expiry
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = DateTime.UtcNow.AddSeconds(-1), // Already expired
                Issuer = _mockConfiguration.Object["JWT:Issuer"],
                Audience = _mockConfiguration.Object["JWT:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_mockConfiguration.Object["JWT:Secret"])),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var expiredToken = _tokenHandler.WriteToken(_tokenHandler.CreateToken(tokenDescriptor));

            // Act
            var result = await _tokenService.ValidateAccessTokenAsync(expiredToken);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Error.Should().Contain("expired");
        }

        [Fact]
        public async Task ValidateAccessToken_WithTamperedToken_ShouldReturnInvalid()
        {
            // Arrange
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = "test@example.com"
            };

            var token = await _tokenService.GenerateAccessTokenAsync(user, new List<string>());

            // Tamper with token
            var tamperedToken = token.Substring(0, token.Length - 10) + "tamperedXX";

            // Act
            var result = await _tokenService.ValidateAccessTokenAsync(tamperedToken);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Error.Should().Contain("Invalid token");
        }

        #endregion

        #region Refresh Token Tests

        [Fact]
        public async Task GenerateRefreshToken_ShouldCreateValidRefreshToken()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var deviceId = "device123";

            // Act
            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(userId, deviceId);

            // Assert
            refreshToken.Should().NotBeNull();
            refreshToken.Token.Should().NotBeNullOrEmpty();
            refreshToken.Token.Length.Should().BeGreaterThan(30);
            refreshToken.UserId.Should().Be(userId);
            refreshToken.DeviceId.Should().Be(deviceId);
            refreshToken.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(7), TimeSpan.FromSeconds(5));
            refreshToken.IsRevoked.Should().BeFalse();

            // Verify token was saved
            _mockRefreshTokenRepository.Verify(x => x.CreateAsync(It.Is<RefreshToken>(rt =>
                rt.UserId == userId &&
                rt.DeviceId == deviceId &&
                rt.IsRevoked == false
            )), Times.Once);
        }

        [Fact]
        public async Task GenerateRefreshToken_WithExtendedExpiry_ShouldSetCorrectExpiration()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var deviceId = "device123";
            var extendedDays = 30;

            // Act
            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(userId, deviceId, extendedDays);

            // Assert
            refreshToken.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(extendedDays), TimeSpan.FromSeconds(5));
        }

        [Fact]
        public async Task ValidateRefreshToken_WithValidToken_ShouldReturnTokenEntity()
        {
            // Arrange
            var refreshToken = new RefreshToken
            {
                TokenId = Guid.NewGuid(),
                Token = "valid_refresh_token",
                UserId = Guid.NewGuid(),
                DeviceId = "device123",
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            _mockRefreshTokenRepository.Setup(x => x.GetByTokenAsync(refreshToken.Token))
                .ReturnsAsync(refreshToken);

            _mockCacheService.Setup(x => x.GetAsync<bool>($"revoked:refresh:{refreshToken.Token}"))
                .ReturnsAsync((bool?)null);

            // Act
            var result = await _tokenService.ValidateRefreshTokenAsync(refreshToken.Token);

            // Assert
            result.Should().NotBeNull();
            result.TokenId.Should().Be(refreshToken.TokenId);
            result.IsRevoked.Should().BeFalse();
        }

        [Fact]
        public async Task ValidateRefreshToken_WithExpiredToken_ShouldThrowException()
        {
            // Arrange
            var refreshToken = new RefreshToken
            {
                Token = "expired_refresh_token",
                ExpiresAt = DateTime.UtcNow.AddMinutes(-1),
                IsRevoked = false
            };

            _mockRefreshTokenRepository.Setup(x => x.GetByTokenAsync(refreshToken.Token))
                .ReturnsAsync(refreshToken);

            // Act & Assert
            await Assert.ThrowsAsync<TokenExpiredException>(
                () => _tokenService.ValidateRefreshTokenAsync(refreshToken.Token));
        }

        [Fact]
        public async Task ValidateRefreshToken_WithRevokedToken_ShouldThrowException()
        {
            // Arrange
            var refreshToken = new RefreshToken
            {
                Token = "revoked_refresh_token",
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = true,
                RevokedReason = "User logged out"
            };

            _mockRefreshTokenRepository.Setup(x => x.GetByTokenAsync(refreshToken.Token))
                .ReturnsAsync(refreshToken);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<TokenRevokedException>(
                () => _tokenService.ValidateRefreshTokenAsync(refreshToken.Token));

            exception.Message.Should().Contain("Token has been revoked");
        }

        [Fact]
        public async Task RotateRefreshToken_ShouldCreateNewAndRevokeOld()
        {
            // Arrange
            var oldToken = new RefreshToken
            {
                TokenId = Guid.NewGuid(),
                Token = "old_refresh_token",
                UserId = Guid.NewGuid(),
                DeviceId = "device123",
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            var user = new User
            {
                UserId = oldToken.UserId,
                Email = "test@example.com"
            };

            // Act
            var result = await _tokenService.RotateRefreshTokenAsync(oldToken, user);

            // Assert
            result.Should().NotBeNull();
            result.AccessToken.Should().NotBeNullOrEmpty();
            result.RefreshToken.Should().NotBeNullOrEmpty();
            result.RefreshToken.Should().NotBe(oldToken.Token);

            // Verify old token was revoked
            _mockRefreshTokenRepository.Verify(x => x.UpdateAsync(It.Is<RefreshToken>(rt =>
                rt.TokenId == oldToken.TokenId &&
                rt.IsRevoked == true &&
                rt.RevokedReason == "Token rotation"
            )), Times.Once);

            // Verify new token was created
            _mockRefreshTokenRepository.Verify(x => x.CreateAsync(It.Is<RefreshToken>(rt =>
                rt.UserId == user.UserId &&
                rt.DeviceId == oldToken.DeviceId &&
                rt.ReplacedByToken == rt.Token
            )), Times.Once);
        }

        #endregion

        #region Token Revocation Tests

        [Fact]
        public async Task RevokeToken_WithValidAccessToken_ShouldAddToBlacklist()
        {
            // Arrange
            var token = "valid_access_token";
            var jwtToken = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddMinutes(15)
            );

            _tokenHandler.Setup(x => x.ReadJwtToken(token))
                .Returns(jwtToken);

            // Act
            var result = await _tokenService.RevokeTokenAsync(token);

            // Assert
            result.Should().BeTrue();

            _mockCacheService.Verify(x => x.SetAsync(
                $"revoked:access:{token}",
                true,
                It.Is<TimeSpan>(ts => ts.TotalMinutes >= 14 && ts.TotalMinutes <= 16)
            ), Times.Once);
        }

        [Fact]
        public async Task RevokeRefreshToken_ShouldMarkAsRevoked()
        {
            // Arrange
            var refreshToken = new RefreshToken
            {
                TokenId = Guid.NewGuid(),
                Token = "refresh_token_to_revoke",
                IsRevoked = false
            };

            _mockRefreshTokenRepository.Setup(x => x.GetByTokenAsync(refreshToken.Token))
                .ReturnsAsync(refreshToken);

            // Act
            var result = await _tokenService.RevokeRefreshTokenAsync(refreshToken.Token, "Manual revocation");

            // Assert
            result.Should().BeTrue();

            _mockRefreshTokenRepository.Verify(x => x.UpdateAsync(It.Is<RefreshToken>(rt =>
                rt.TokenId == refreshToken.TokenId &&
                rt.IsRevoked == true &&
                rt.RevokedReason == "Manual revocation"
            )), Times.Once);

            _mockCacheService.Verify(x => x.SetAsync(
                $"revoked:refresh:{refreshToken.Token}",
                true,
                It.IsAny<TimeSpan>()
            ), Times.Once);
        }

        [Fact]
        public async Task RevokeAllUserTokens_ShouldRevokeAllActiveTokens()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var activeTokens = new List<RefreshToken>
            {
                new RefreshToken { TokenId = Guid.NewGuid(), Token = "token1", IsRevoked = false },
                new RefreshToken { TokenId = Guid.NewGuid(), Token = "token2", IsRevoked = false },
                new RefreshToken { TokenId = Guid.NewGuid(), Token = "token3", IsRevoked = true } // Already revoked
            };

            _mockRefreshTokenRepository.Setup(x => x.GetActiveTokensByUserIdAsync(userId))
                .ReturnsAsync(activeTokens.Where(t => !t.IsRevoked).ToList());

            // Act
            var result = await _tokenService.RevokeAllUserTokensAsync(userId, "Security reset");

            // Assert
            result.Should().Be(2); // Only active tokens

            foreach (var token in activeTokens.Where(t => !t.IsRevoked))
            {
                _mockRefreshTokenRepository.Verify(x => x.UpdateAsync(It.Is<RefreshToken>(rt =>
                    rt.TokenId == token.TokenId &&
                    rt.IsRevoked == true &&
                    rt.RevokedReason == "Security reset"
                )), Times.Once);
            }
        }

        #endregion

        #region Token Blacklist Tests

        [Fact]
        public async Task IsTokenBlacklisted_WithBlacklistedToken_ShouldReturnTrue()
        {
            // Arrange
            var token = "blacklisted_token";

            _mockCacheService.Setup(x => x.GetAsync<bool>($"revoked:access:{token}"))
                .ReturnsAsync(true);

            // Act
            var result = await _tokenService.IsTokenBlacklistedAsync(token);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task IsTokenBlacklisted_WithValidToken_ShouldReturnFalse()
        {
            // Arrange
            var token = "valid_token";

            _mockCacheService.Setup(x => x.GetAsync<bool>($"revoked:access:{token}"))
                .ReturnsAsync((bool?)null);

            // Act
            var result = await _tokenService.IsTokenBlacklistedAsync(token);

            // Assert
            result.Should().BeFalse();
        }

        #endregion

        #region MFA Token Tests

        [Fact]
        public async Task GenerateMFAToken_ShouldCreateShortLivedToken()
        {
            // Arrange
            var userId = Guid.NewGuid();

            // Act
            var token = await _tokenService.GenerateMFAChallengeTokenAsync(userId);

            // Assert
            token.Should().NotBeNullOrEmpty();

            // Verify it's stored in cache with short expiry
            _mockCacheService.Verify(x => x.SetAsync(
                $"mfa:challenge:{It.IsAny<string>()}",
                userId,
                TimeSpan.FromMinutes(5)
            ), Times.Once);
        }

        [Fact]
        public async Task ValidateMFAToken_WithValidToken_ShouldReturnUserId()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var mfaToken = "mfa_challenge_token";

            _mockCacheService.Setup(x => x.GetAsync<Guid>($"mfa:challenge:{mfaToken}"))
                .ReturnsAsync(userId);

            // Act
            var result = await _tokenService.ValidateMFAChallengeTokenAsync(mfaToken);

            // Assert
            result.Should().Be(userId);

            // Verify token was removed after use
            _mockCacheService.Verify(x => x.RemoveAsync($"mfa:challenge:{mfaToken}"), Times.Once);
        }

        #endregion

        #region Email Verification Token Tests

        [Fact]
        public async Task GenerateEmailVerificationToken_ShouldCreateSecureToken()
        {
            // Arrange
            var userId = Guid.NewGuid();

            // Act
            var token = await _tokenService.GenerateEmailVerificationTokenAsync(userId);

            // Assert
            token.Should().NotBeNullOrEmpty();
            token.Length.Should().BeGreaterThan(30);

            _mockCacheService.Verify(x => x.SetAsync(
                $"email:verify:{token}",
                userId,
                TimeSpan.FromHours(24)
            ), Times.Once);
        }

        [Fact]
        public async Task ValidateEmailVerificationToken_WithExpiredToken_ShouldThrowException()
        {
            // Arrange
            var token = "expired_email_token";

            _mockCacheService.Setup(x => x.GetAsync<Guid>($"email:verify:{token}"))
                .ReturnsAsync((Guid?)null);

            // Act & Assert
            await Assert.ThrowsAsync<TokenExpiredException>(
                () => _tokenService.ValidateEmailVerificationTokenAsync(token));
        }

        #endregion

        #region Helper Methods

        private TokenValidationParameters GetValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _mockConfiguration.Object["JWT:Issuer"],
                ValidAudience = _mockConfiguration.Object["JWT:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    System.Text.Encoding.UTF8.GetBytes(_mockConfiguration.Object["JWT:Secret"])),
                ClockSkew = TimeSpan.Zero
            };
        }

        #endregion
    }
}
