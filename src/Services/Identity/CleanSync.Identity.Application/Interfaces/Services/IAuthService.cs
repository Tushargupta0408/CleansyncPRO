using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.DTOs.Response;

namespace CleanSync.Identity.Application.Interfaces.Services
{
    /// <summary>
    /// Service contract for authentication-related operations.
    /// </summary>
    public interface IAuthService
    {
        Task<TokenResponseDto> RegisterCustomerAsync(CustomerRegisterDto dto);
        Task<TokenResponseDto> RegisterWorkerAsync(WorkerRegisterDto dto);
        Task<TokenResponseDto> LoginAsync(LoginDto dto);
    }
}
