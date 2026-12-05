using Microsoft.EntityFrameworkCore;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Services;

namespace RigidProAPI.Repositories
{
    public class DashboardRepository(
        AppDbContext context,
        ICurrentUserService currentUserService) : IDashboardRepository
    {
        private readonly AppDbContext context = context;
        private readonly ICurrentUserService currentUserService = currentUserService;

        public async Task<Result<int>> GetEmployeeCount()
        {
            var count = await context.Employees.AsNoTracking()
                .CountAsync(x => x.Status == Status.Active);

            return await Result<int>.SuccessAsync("Employee count retrieved successfully.", count);
        }

        public async Task<Result<int>> GetScheduledTaskCount()
        {
            var today = DateTime.Today;

            var query = context.EmployeeTasks.AsNoTracking()
                .Where(x => x.Status == Status.Active && x.ScheduledOn >= today);

            if (string.Equals(currentUserService.RoleName, "Employee", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.EmployeeId == currentUserService.EmployeeId);
            }

            var count = await query.CountAsync();

            return await Result<int>.SuccessAsync("Scheduled task count retrieved successfully.", count);
        }
    }
}
