using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.DTOs.Response;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Domain.Enums;
using CleanSync.Identity.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CleanSync.Identity.Infrastructure.Services
{
    /// <summary>
    /// Provides authentication operations such as registering customers and workers.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IdentityDbContext _dbContext;
        private readonly UserManager<User> _userManager;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly TokenService _tokenService;

        public AuthService(
            IdentityDbContext dbContext,
            UserManager<User> userManager,
            IPasswordHasher<User> passwordHasher,
            TokenService tokenService)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<TokenResponseDto> RegisterCustomerAsync(CustomerRegisterDto dto)
        {
            Console.WriteLine("➡️ RegisterCustomerAsync: " + JsonSerializer.Serialize(dto));
            var normalizedEmail = _userManager.NormalizeEmail(dto.Email);

            try
            {
                if (await _userManager.Users.AnyAsync(u => u.NormalizedEmail == normalizedEmail))
                    throw new Exception("Email is already registered.");

                var user = new User
                {
                    UserName = dto.Email,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    UserType = UserType.Customer
                };

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    throw new Exception("Customer registration failed: " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));

                var customer = new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    DateOfBirth = dto.DateOfBirth,
                    AddressLine1 = dto.AddressLine1,
                    AddressLine2 = dto.AddressLine2,
                    City = dto.City,
                    StateProvince = dto.StateProvince,
                    PostalCode = dto.PostalCode,
                    Country = dto.Country,
                    CreatedAt = DateTime.UtcNow,
                    Status = AccountStatus.Active,
                    EmailVerificationToken = Guid.NewGuid().ToString(),
                    IsEmailVerified = false,
                    UserId = user.Id
                };

                _dbContext.Customers.Add(customer);

                try
                {
                    await _dbContext.SaveChangesAsync();
                    Console.WriteLine("✅ Customer saved.");
                }
                catch (Exception dbEx)
                {
                    Console.WriteLine("❌ DB Save Error (Customer): " + dbEx.Message);
                    throw;
                }

                var token = _tokenService.GenerateTokenForCustomer(customer);
                return new TokenResponseDto
                {
                    AccessToken = token,
                    ExpiresIn = 3600,
                    UserName = user.Email!
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error in RegisterCustomerAsync: " + ex.Message);
                throw;
            }
        }

        public async Task<TokenResponseDto> RegisterWorkerAsync(WorkerRegisterDto dto)
        {
            Console.WriteLine("➡️ RegisterWorkerAsync: " + JsonSerializer.Serialize(dto));
            

            try
            {
                if (await _userManager.FindByEmailAsync(dto.Email) is not null)
                    throw new Exception("Email is already registered.");

                var user = new User
                {
                    UserName = dto.Email,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    UserType = UserType.Worker
                };

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    throw new Exception("Worker registration failed: " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));

                string? savedFilePath = null;
                if (dto.GovernmentId != null && dto.GovernmentId.Length > 0)
                {
                    try
                    {
                        var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "GovernmentIds");
                        Directory.CreateDirectory(folderPath);

                        var fileName = $"{user.Id}_{Path.GetFileName(dto.GovernmentId.FileName)}";
                        var fullPath = Path.Combine(folderPath, fileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await dto.GovernmentId.CopyToAsync(stream);
                        }

                        savedFilePath = Path.Combine("Uploads", "GovernmentIds", fileName);
                    }
                    catch (Exception fileEx)
                    {
                        Console.WriteLine("❌ Error while saving Government ID file: " + fileEx.Message);
                        await _userManager.DeleteAsync(user);
                        throw new Exception("File upload failed.");
                    }
                }

                var worker = new Worker
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    DateOfBirth = dto.DateOfBirth,
                    AddressLine1 = dto.AddressLine1,
                    AddressLine2 = dto.AddressLine2,
                    City = dto.City,
                    StateProvince = dto.StateProvince,
                    PostalCode = dto.PostalCode,
                    Country = dto.Country,
                    CreatedAt = DateTime.UtcNow,
                    Skills = dto.Skills,
                    YearsOfExperience = dto.YearsOfExperience,
                    Status = WorkerStatus.PendingApproval,
                    GovernmentId = savedFilePath,
                     HasAcceptedTerms = dto.TermsAccepted,
                    TermsAcceptedAt = dto.TermsAccepted ? DateTime.UtcNow : null,
                };

                _dbContext.Workers.Add(worker);

                try
                {
                    await _dbContext.SaveChangesAsync();
                    Console.WriteLine("✅ Worker profile saved successfully.");
                }
                catch (Exception dbEx)
                {
                    await _userManager.DeleteAsync(user);
                    Console.WriteLine("❌ Error saving worker profile: " + dbEx.Message);
                    throw;
                }

                var token = _tokenService.GenerateTokenForWorker(worker);
                return new TokenResponseDto
                {
                    AccessToken = token,
                    ExpiresIn = 3600,
                    UserName = user.Email!
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Exception in RegisterWorkerAsync: " + ex);
                throw;
            }
        }

        public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
        {
            Console.WriteLine("➡️ LoginAsync: " + JsonSerializer.Serialize(dto));
            var normalizedEmail = _userManager.NormalizeEmail(dto.Email);

            var user = await _userManager.Users
                .Include(u => u.CustomerProfile)
                .Include(u => u.WorkerProfile)
                .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail);

            if (user == null)
                throw new Exception("Invalid credentials.");

            var isValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isValid)
                throw new Exception("Invalid credentials.");

            if (user.CustomerProfile != null)
            {
                var token = _tokenService.GenerateTokenForCustomer(user.CustomerProfile);
                return new TokenResponseDto
                {
                    AccessToken = token,
                    ExpiresIn = 3600,
                    UserName = user.Email!
                };
            }

            if (user.WorkerProfile != null)
            {
                var token = _tokenService.GenerateTokenForWorker(user.WorkerProfile);
                return new TokenResponseDto
                {
                    AccessToken = token,
                    ExpiresIn = 3600,
                    UserName = user.Email!
                };
            }

            throw new Exception("No valid customer or worker profile found.");
        }
    }
}
