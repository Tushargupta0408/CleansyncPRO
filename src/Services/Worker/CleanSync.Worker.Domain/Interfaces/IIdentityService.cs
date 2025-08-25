using CleanSync.Worker.Domain.Entities;

namespace CleanSync.Worker.Domain.Interfaces
{
    public interface IIdentityService
    {
        Task<List<Workers>> GetAllWorkersAsync();
    }
}
