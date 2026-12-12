using Microsoft.EntityFrameworkCore;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Services;
using TaskStatus = RigidProAPI.Shared.Enum.TaskStatus;

namespace RigidProAPI.Repositories
{
    public class DashboardRepository(
        AppDbContext context,
        ICurrentUserService currentUserService) : IDashboardRepository
    {
        private readonly AppDbContext context = context;
        private readonly ICurrentUserService currentUserService = currentUserService;

        public Task<Result<int>> GetPendingApprovalTaskCount() =>
            GetTaskCountByStatusAsync(TaskStatus.PendingApproval, "Pending approval task count retrieved successfully.");

        public Task<Result<int>> GetApprovedTaskCount() =>
            GetTaskCountByStatusAsync(TaskStatus.Approved, "Approved task count retrieved successfully.");

        public Task<Result<int>> GetRejectedTaskCount() =>
            GetTaskCountByStatusAsync(TaskStatus.Rejected, "Rejected task count retrieved successfully.");

        public Task<Result<int>> GetCompletedTaskCount() =>
            GetTaskCountByStatusAsync(TaskStatus.Completed, "Completed task count retrieved successfully.");

        private async Task<Result<int>> GetTaskCountByStatusAsync(TaskStatus taskStatus, string successMessage)
        {
            var query = context.EmployeeTasks.AsNoTracking()
                .Where(x => x.Status == Status.Active && x.TaskStatus == taskStatus);

            if (string.Equals(currentUserService.RoleName, "Employee", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.EmployeeId == currentUserService.EmployeeId);
            }

            var count = await query.CountAsync();

            return await Result<int>.SuccessAsync(successMessage, count);
        }
    }
}
