using Microsoft.AspNetCore.Identity;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Application.DTOs.Request;

namespace CleanSync.Identity.Application.Services
{
    public class UserService
    {
        private readonly UserManager<User> _userManager;

        public UserService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IdentityResult> RegisterCustomerAsync(CustomerRegisterDto dto)
        {
            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                EmailConfirmed = true // Change to false if you want to do email verification
            };

            return await _userManager.CreateAsync(user, dto.Password);
        }
    
        public async Task<IdentityResult> RegisterWorkerAsync(WorkerRegisterDto dto)
        {
            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                EmailConfirmed = true // Change to false if you want to do email verification
            };

            return await _userManager.CreateAsync(user, dto.Password);
        }
    }
}
