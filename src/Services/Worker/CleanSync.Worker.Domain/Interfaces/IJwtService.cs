using CleanSync.Worker.Domain.Entities;

namespace CleanSync.Worker.Domain.Interfaces
{
    public interface IJwtService
    {
        Task<JwtClaim?> GetClaimsFromTokenAsync(string token);
        Task<List<string>> GetWorkerEmailsFromTokenAsync(string token);
    }
}
