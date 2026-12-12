using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<Result<int>> GetPendingApprovalTaskCount();
        Task<Result<int>> GetApprovedTaskCount();
        Task<Result<int>> GetRejectedTaskCount();
        Task<Result<int>> GetCompletedTaskCount();
    }
}
