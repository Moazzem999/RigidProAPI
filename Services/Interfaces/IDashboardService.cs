using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<Result<int>> GetEmployeeCount();
        Task<Result<int>> GetScheduledTaskCount();
    }
}
