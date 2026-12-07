using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.EmployeeTask;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Services;
using TaskStatus = RigidProAPI.Shared.Enum.TaskStatus;

namespace RigidProAPI.Repositories
{
    public class EmployeeTaskRepository(AppDbContext context, ICurrentUserService currentUserService) : IEmployeeTaskRepository
    {
        private readonly AppDbContext context = context;
        private readonly ICurrentUserService currentUserService = currentUserService;

        public async Task<Result<PagedResult<EmployeeTaskResponseDto>>> GetAll(EmployeeTaskSearchDto searchDto)
        {
            var query = context.EmployeeTasks.AsNoTracking()
                .Include(x => x.Employee)
                .Include(x => x.ApprovedByUser)
                .Where(x => x.Status == Status.Active);

            if (string.Equals(currentUserService.RoleName, "Employee", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.EmployeeId == currentUserService.EmployeeId);
            }

            return await GetPagedTasks(query, searchDto);
        }

        public async Task<Result<EmployeeTaskResponseDto>> GetById(long id)
        {
            var entity = await context.EmployeeTasks.AsNoTracking()
                .Include(x => x.Employee)
                .Include(x => x.ApprovedByUser)
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<EmployeeTaskResponseDto>.RecordNotFoundAsync("Employee task not found.");
            }

            return await Result<EmployeeTaskResponseDto>.SuccessAsync("Employee task retrieved successfully.", MapToDto(entity));
        }

        public async Task<Result<long>> Create(EmployeeTaskRequestDto dto)
        {
            if (dto == null)
            {
                return await Result<long>.BadRequestAsync("Invalid request data.");
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return await Result<long>.BadRequestAsync("Task title is required.");
            }

            var employeeId = dto.EmployeeId is > 0 ? dto.EmployeeId.Value : currentUserService.EmployeeId;

            var employee = await context.Employees.AsNoTracking()
                .Where(e => e.Id == employeeId && e.Status == Status.Active)
                .Select(e => new { e.Id, e.CompanyId })
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                return await Result<long>.RecordNotFoundAsync("Employee not found.");
            }

            if (dto.TaskStatus.HasValue && !Enum.IsDefined(typeof(TaskStatus), dto.TaskStatus.Value))
            {
                return await Result<long>.BadRequestAsync("Invalid task status.");
            }

            var taskStatus = dto.TaskStatus ?? TaskStatus.PendingApproval;

            var newEntity = new EmployeeTaskEntity
            {
                CompanyId = employee.CompanyId,
                EmployeeId = employee.Id,
                Title = dto.Title.Trim(),
                Description = dto.Description,
                ScheduledOn = dto.ScheduledOn,
                TaskStatus = taskStatus,
                ApprovedBy = taskStatus == TaskStatus.Approved && currentUserService.UserId > 0 ? currentUserService.UserId : null,
                ApprovedOn = taskStatus == TaskStatus.Approved ? DateTime.Now : null
            };

            context.EmployeeTasks.Add(newEntity);
            await context.SaveChangesAsync();

            return await Result<long>.SuccessAsync("Employee task successfully created.", newEntity.Id);
        }

        public async Task<Result<EmployeeTaskResponseDto>> Update(EmployeeTaskRequestDto dto)
        {
            if (dto == null)
            {
                return await Result<EmployeeTaskResponseDto>.BadRequestAsync("Invalid request data.");
            }

            var entity = await context.EmployeeTasks
                .Include(x => x.Employee)
                .Include(x => x.ApprovedByUser)
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<EmployeeTaskResponseDto>.RecordNotFoundAsync("Employee task not found.");
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return await Result<EmployeeTaskResponseDto>.BadRequestAsync("Task title is required.");
            }

            if (dto.EmployeeId is > 0 && dto.EmployeeId.Value != entity.EmployeeId)
            {
                var employeeExists = await context.Employees.AsNoTracking()
                    .AnyAsync(e => e.Id == dto.EmployeeId.Value && e.Status == Status.Active);
                if (!employeeExists)
                {
                    return await Result<EmployeeTaskResponseDto>.RecordNotFoundAsync("Employee not found.");
                }

                entity.EmployeeId = dto.EmployeeId.Value;
            }

            if (dto.TaskStatus.HasValue)
            {
                if (!Enum.IsDefined(typeof(TaskStatus), dto.TaskStatus.Value))
                {
                    return await Result<EmployeeTaskResponseDto>.BadRequestAsync("Invalid task status.");
                }

                if (dto.TaskStatus.Value != entity.TaskStatus)
                {
                    entity.TaskStatus = dto.TaskStatus.Value;

                    if (dto.TaskStatus.Value == TaskStatus.Approved)
                    {
                        entity.ApprovedBy = currentUserService.UserId > 0 ? currentUserService.UserId : null;
                        entity.ApprovedOn = DateTime.Now;
                    }
                    else if (dto.TaskStatus.Value == TaskStatus.PendingApproval)
                    {
                        entity.ApprovedBy = null;
                        entity.ApprovedOn = null;
                    }
                }
            }

            entity.Title = dto.Title.Trim();
            entity.Description = dto.Description;
            entity.ScheduledOn = dto.ScheduledOn;

            context.EmployeeTasks.Update(entity);
            await context.SaveChangesAsync();

            if (entity.Employee?.Id != entity.EmployeeId)
            {
                await context.Entry(entity).Reference(x => x.Employee).LoadAsync();
            }

            if (entity.ApprovedBy.HasValue && entity.ApprovedByUser?.Id != entity.ApprovedBy)
            {
                await context.Entry(entity).Reference(x => x.ApprovedByUser).LoadAsync();
            }

            return await Result<EmployeeTaskResponseDto>.SuccessAsync("Employee task successfully updated.", MapToDto(entity));
        }

        public async Task<Result<bool>> Delete(long id)
        {
            var entity = await context.EmployeeTasks
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<bool>.RecordNotFoundAsync("Employee task not found.");
            }

            entity.Status = Status.Deleted;

            context.EmployeeTasks.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("Employee task successfully deleted.", true);
        }

        private static async Task<Result<PagedResult<EmployeeTaskResponseDto>>> GetPagedTasks(
            IQueryable<EmployeeTaskEntity> query,
            EmployeeTaskSearchDto searchDto)
        {
            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            if (searchDto.TaskStatus.HasValue)
            {
                query = query.Where(x => x.TaskStatus == searchDto.TaskStatus.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.Trim();
                query = query.Where(x =>
                    x.Title.Contains(searchTerm) ||
                    (x.Description != null && x.Description.Contains(searchTerm)) ||
                    (x.Employee != null && x.Employee.Name.Contains(searchTerm))
                );
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var tasks = data.Select(MapToDto).ToList();
            var pagedResult = new PagedResult<EmployeeTaskResponseDto>(tasks, totalCount, pageNumber, pageSize);

            return await Result<PagedResult<EmployeeTaskResponseDto>>.SuccessAsync("Employee tasks retrieved successfully.", pagedResult);
        }

        private static EmployeeTaskResponseDto MapToDto(EmployeeTaskEntity x)
        {
            return new EmployeeTaskResponseDto
            {
                Id = x.Id,
                EmployeeId = x.EmployeeId,
                EmployeeCode = x.Employee?.EmployeeCode ?? string.Empty,
                EmployeeName = x.Employee?.Name ?? string.Empty,
                ImagePath = x.Employee?.ImagePath,
                Title = x.Title,
                Description = x.Description,
                ScheduledOn = x.ScheduledOn,
                TaskStatus = x.TaskStatus,
                ApprovedBy = x.ApprovedBy,
                ApprovedByName = x.ApprovedByUser?.Name,
                ApprovedOn = x.ApprovedOn,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            };
        }
    }
}
