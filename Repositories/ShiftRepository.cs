using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.Shift;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories
{
    public class ShiftRepository(AppDbContext context) : IShiftRepository
    {
        private readonly AppDbContext context = context;

        public async Task<Result<PagedResult<ShiftResponseDto>>> GetAll(ShiftSearchDto searchDto)
        {
            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            var query = context.Shifts.AsNoTracking()
                .Where(x => x.Status == Status.Active);

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var term = searchDto.SearchTerm.Trim();
                query = query.Where(x => x.Name.Contains(term));
            }

            var totalCount = await query.CountAsync();
            var data = await query
                .OrderByDescending(x => x.IsDefault)
                .ThenBy(x => x.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var result = new PagedResult<ShiftResponseDto>(data.Select(MapToDto).ToList(), totalCount, pageNumber, pageSize);
            return await Result<PagedResult<ShiftResponseDto>>.SuccessAsync("Shifts retrieved successfully.", result);
        }

        public async Task<Result<List<ShiftResponseDto>>> GetAllActive()
        {
            var data = await context.Shifts.AsNoTracking()
                .Where(x => x.Status == Status.Active)
                .OrderByDescending(x => x.IsDefault)
                .ThenBy(x => x.Name)
                .ToListAsync();

            return await Result<List<ShiftResponseDto>>.SuccessAsync("Shifts retrieved successfully.", data.Select(MapToDto).ToList());
        }

        public async Task<Result<ShiftResponseDto>> GetById(long id)
        {
            var entity = await context.Shifts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<ShiftResponseDto>.RecordNotFoundAsync("Shift not found.");
            }

            return await Result<ShiftResponseDto>.SuccessAsync("Shift retrieved successfully.", MapToDto(entity));
        }

        public async Task<Result<long>> Create(ShiftRequestDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
            {
                return await Result<long>.BadRequestAsync("Shift name is required.");
            }

            var name = dto.Name.Trim();
            var exists = await context.Shifts.AsNoTracking()
                .AnyAsync(x => x.Name == name && x.Status == Status.Active);

            if (exists)
            {
                return await Result<long>.RecordAlreadyExistAsync("A shift with this name already exists.");
            }

            if (dto.IsDefault)
            {
                await ClearDefaultShiftAsync();
            }

            var isNightShift = dto.IsNightShift || dto.EndTime <= dto.StartTime;
            var entity = new ShiftEntity
            {
                Name = name,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                IsNightShift = isNightShift,
                GraceMinutes = Math.Max(0, dto.GraceMinutes),
                HalfDayThresholdMinutes = dto.HalfDayThresholdMinutes,
                DayCutoffTime = dto.DayCutoffTime ?? (isNightShift ? new TimeSpan(12, 0, 0) : null),
                IsDefault = dto.IsDefault
            };

            context.Shifts.Add(entity);
            await context.SaveChangesAsync();

            return await Result<long>.SuccessAsync("Shift created successfully.", entity.Id);
        }

        public async Task<Result<ShiftResponseDto>> Update(ShiftRequestDto dto)
        {
            if (dto == null || dto.Id <= 0)
            {
                return await Result<ShiftResponseDto>.BadRequestAsync("Valid Shift Id is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return await Result<ShiftResponseDto>.BadRequestAsync("Shift name is required.");
            }

            var entity = await context.Shifts
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<ShiftResponseDto>.RecordNotFoundAsync("Shift not found.");
            }

            var name = dto.Name.Trim();
            var exists = await context.Shifts.AsNoTracking()
                .AnyAsync(x => x.Id != dto.Id && x.Name == name && x.Status == Status.Active);

            if (exists)
            {
                return await Result<ShiftResponseDto>.RecordAlreadyExistAsync("A shift with this name already exists.");
            }

            if (dto.IsDefault && !entity.IsDefault)
            {
                await ClearDefaultShiftAsync(entity.Id);
            }

            var isNightShift = dto.IsNightShift || dto.EndTime <= dto.StartTime;
            entity.Name = name;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.IsNightShift = isNightShift;
            entity.GraceMinutes = Math.Max(0, dto.GraceMinutes);
            entity.HalfDayThresholdMinutes = dto.HalfDayThresholdMinutes;
            entity.DayCutoffTime = dto.DayCutoffTime ?? (isNightShift ? new TimeSpan(12, 0, 0) : null);
            entity.IsDefault = dto.IsDefault;

            context.Shifts.Update(entity);
            await context.SaveChangesAsync();

            return await Result<ShiftResponseDto>.SuccessAsync("Shift updated successfully.", MapToDto(entity));
        }

        public async Task<Result<bool>> Delete(long id)
        {
            var entity = await context.Shifts
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<bool>.RecordNotFoundAsync("Shift not found.");
            }

            entity.Status = Status.Deleted;
            entity.IsDefault = false;
            context.Shifts.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("Shift deleted successfully.", true);
        }

        private async Task ClearDefaultShiftAsync(long? excludeId = null)
        {
            var defaults = await context.Shifts
                .Where(x => x.Status == Status.Active && x.IsDefault && (excludeId == null || x.Id != excludeId))
                .ToListAsync();

            foreach (var shift in defaults)
            {
                shift.IsDefault = false;
            }
        }

        private static ShiftResponseDto MapToDto(ShiftEntity x)
        {
            return new ShiftResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                IsNightShift = x.IsNightShift,
                GraceMinutes = x.GraceMinutes,
                HalfDayThresholdMinutes = x.HalfDayThresholdMinutes,
                DayCutoffTime = x.DayCutoffTime,
                IsDefault = x.IsDefault,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            };
        }
    }
}
