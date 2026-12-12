using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
    {
        private readonly IDashboardRepository dashboardRepository = dashboardRepository;

        public async Task<Result<int>> GetPendingApprovalTaskCount()
        {
            return await dashboardRepository.GetPendingApprovalTaskCount();
        }

        public async Task<Result<int>> GetApprovedTaskCount()
        {
            return await dashboardRepository.GetApprovedTaskCount();
        }

        public async Task<Result<int>> GetRejectedTaskCount()
        {
            return await dashboardRepository.GetRejectedTaskCount();
        }

        public async Task<Result<int>> GetCompletedTaskCount()
        {
            return await dashboardRepository.GetCompletedTaskCount();
        }
    }
}
