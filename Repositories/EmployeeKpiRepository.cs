using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.EmployeeKpi;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Services;
using TaskStatus = RigidProAPI.Shared.Enum.TaskStatus;

namespace RigidProAPI.Repositories
{
    public class EmployeeKpiRepository(
        AppDbContext context,
        ICurrentUserService currentUserService) : IEmployeeKpiRepository
    {
        private readonly AppDbContext context = context;
        private readonly ICurrentUserService currentUserService = currentUserService;

        public async Task<Result<PagedResult<EmployeeKpiResponseDto>>> GetAll(EmployeeKpiSearchDto searchDto)
        {
            var pageNumber = searchDto.PageNumber > 0 ? searchDto.PageNumber : 1;
            var pageSize = searchDto.PageSize > 0 ? searchDto.PageSize : 10;

            var employeesQuery = BuildScopedEmployeeQuery();

            if (searchDto.EmployeeId is > 0)
            {
                employeesQuery = employeesQuery.Where(e => e.Id == searchDto.EmployeeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var term = searchDto.SearchTerm.Trim().ToLower();
                employeesQuery = employeesQuery.Where(e =>
                    e.Name.ToLower().Contains(term) ||
                    e.EmployeeCode.ToLower().Contains(term) ||
                    e.Designation.ToLower().Contains(term));
            }

            var totalCount = await employeesQuery.CountAsync();

            var kpiQuery = ProjectKpiQuery(employeesQuery, searchDto.FromDate, searchDto.ToDate)
                .OrderByDescending(x => x.TotalTasks > 0 ? (decimal)x.CompletedCount / x.TotalTasks : 0m)
                .ThenByDescending(x => x.CompletedCount)
                .ThenBy(x => x.EmployeeName);

            var rawItems = await kpiQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var items = rawItems.Select(ToResponseDto).ToList();
            var pagedResult = new PagedResult<EmployeeKpiResponseDto>(items, totalCount, pageNumber, pageSize);

            return await Result<PagedResult<EmployeeKpiResponseDto>>.SuccessAsync(
                "Employee KPI retrieved successfully.",
                pagedResult);
        }

        public async Task<Result<EmployeeKpiResponseDto>> GetByEmployeeId(
            long employeeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            if (employeeId <= 0)
            {
                return await Result<EmployeeKpiResponseDto>.BadRequestAsync("Invalid employee ID.");
            }

            if (IsEmployeeRole() && employeeId != currentUserService.EmployeeId)
            {
                return await Result<EmployeeKpiResponseDto>.RecordNotFoundAsync("Employee not found.");
            }

            var employeesQuery = BuildScopedEmployeeQuery()
                .Where(e => e.Id == employeeId);

            var rawItem = await ProjectKpiQuery(employeesQuery, fromDate, toDate)
                .FirstOrDefaultAsync();

            if (rawItem == null)
            {
                return await Result<EmployeeKpiResponseDto>.RecordNotFoundAsync("Employee not found.");
            }

            return await Result<EmployeeKpiResponseDto>.SuccessAsync(
                "Employee KPI retrieved successfully.",
                ToResponseDto(rawItem));
        }

        private IQueryable<EmployeeEntity> BuildScopedEmployeeQuery()
        {
            var query = context.Employees.AsNoTracking()
                .Where(e => e.Status == Status.Active);

            if (IsEmployeeRole())
            {
                query = query.Where(e => e.Id == currentUserService.EmployeeId);
            }

            return query;
        }

        private bool IsEmployeeRole() =>
            string.Equals(currentUserService.RoleName, "Employee", StringComparison.OrdinalIgnoreCase);

        private static IQueryable<EmployeeKpiRaw> ProjectKpiQuery(
            IQueryable<EmployeeEntity> employeesQuery,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var from = fromDate?.Date;
            var toExclusive = toDate?.Date.AddDays(1);

            return employeesQuery.Select(e => new EmployeeKpiRaw
            {
                EmployeeId = e.Id,
                EmployeeCode = e.EmployeeCode,
                EmployeeName = e.Name,
                Designation = e.Designation,
                ImagePath = e.ImagePath,
                TotalTasks = e.EmployeeTasks.Count(t =>
                    t.Status == Status.Active &&
                    (!from.HasValue || t.ScheduledOn >= from.Value) &&
                    (!toExclusive.HasValue || t.ScheduledOn < toExclusive.Value)),
                PendingApprovalCount = e.EmployeeTasks.Count(t =>
                    t.Status == Status.Active &&
                    t.TaskStatus == TaskStatus.PendingApproval &&
                    (!from.HasValue || t.ScheduledOn >= from.Value) &&
                    (!toExclusive.HasValue || t.ScheduledOn < toExclusive.Value)),
                ApprovedCount = e.EmployeeTasks.Count(t =>
                    t.Status == Status.Active &&
                    t.TaskStatus == TaskStatus.Approved &&
                    (!from.HasValue || t.ScheduledOn >= from.Value) &&
                    (!toExclusive.HasValue || t.ScheduledOn < toExclusive.Value)),
                RejectedCount = e.EmployeeTasks.Count(t =>
                    t.Status == Status.Active &&
                    t.TaskStatus == TaskStatus.Rejected &&
                    (!from.HasValue || t.ScheduledOn >= from.Value) &&
                    (!toExclusive.HasValue || t.ScheduledOn < toExclusive.Value)),
                CompletedCount = e.EmployeeTasks.Count(t =>
                    t.Status == Status.Active &&
                    t.TaskStatus == TaskStatus.Completed &&
                    (!from.HasValue || t.ScheduledOn >= from.Value) &&
                    (!toExclusive.HasValue || t.ScheduledOn < toExclusive.Value))
            });
        }

        private static EmployeeKpiResponseDto ToResponseDto(EmployeeKpiRaw raw)
        {
            return new EmployeeKpiResponseDto
            {
                EmployeeId = raw.EmployeeId,
                EmployeeCode = raw.EmployeeCode,
                EmployeeName = raw.EmployeeName,
                Designation = raw.Designation,
                ImagePath = raw.ImagePath,
                TotalTasks = raw.TotalTasks,
                PendingApprovalCount = raw.PendingApprovalCount,
                ApprovedCount = raw.ApprovedCount,
                RejectedCount = raw.RejectedCount,
                CompletedCount = raw.CompletedCount,
                CompletionRate = CalculatePercentage(raw.CompletedCount, raw.TotalTasks),
                ApprovalRate = CalculatePercentage(raw.ApprovedCount + raw.CompletedCount, raw.TotalTasks),
                RejectionRate = CalculatePercentage(raw.RejectedCount, raw.TotalTasks),
                PendingApprovalRate = CalculatePercentage(raw.PendingApprovalCount, raw.TotalTasks)
            };
        }

        private static decimal CalculatePercentage(int part, int total) =>
            total > 0 ? Math.Round((decimal)part * 100m / total, 2) : 0m;

        private sealed class EmployeeKpiRaw
        {
            public long EmployeeId { get; set; }
            public string EmployeeCode { get; set; } = string.Empty;
            public string EmployeeName { get; set; } = string.Empty;
            public string Designation { get; set; } = string.Empty;
            public string? ImagePath { get; set; }
            public int TotalTasks { get; set; }
            public int PendingApprovalCount { get; set; }
            public int ApprovedCount { get; set; }
            public int RejectedCount { get; set; }
            public int CompletedCount { get; set; }
        }
    }
}
