using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<Result<int>> GetEmployeeCount();
        Task<Result<int>> GetScheduledTaskCount();
    }
}
