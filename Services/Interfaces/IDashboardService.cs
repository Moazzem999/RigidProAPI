using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<Result<int>> GetPendingApprovalTaskCount();
        Task<Result<int>> GetApprovedTaskCount();
        Task<Result<int>> GetRejectedTaskCount();
        Task<Result<int>> GetCompletedTaskCount();
    }
}
