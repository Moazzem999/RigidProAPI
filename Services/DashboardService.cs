using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
    {
        private readonly IDashboardRepository dashboardRepository = dashboardRepository;

        public async Task<Result<int>> GetEmployeeCount()
        {
            return await dashboardRepository.GetEmployeeCount();
        }

        public async Task<Result<int>> GetScheduledTaskCount()
        {
            return await dashboardRepository.GetScheduledTaskCount();
        }
    }
}
