using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.UserRoleMapping;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Services;

namespace RigidProAPI.Repositories
{
    public class UserRoleMappingRepository(AppDbContext context, ICurrentUserService currentUserService) : IUserRoleMappingRepository
    {
        private readonly AppDbContext context = context;
        private readonly ICurrentUserService currentUserService = currentUserService;

        public async Task<Result<PagedResult<UserRoleMappingResponseDto>>> GetAll(UserRoleMappingSearchDto searchDto)
        {
            if (searchDto.CompanyId <= 0)
            {
                return await Result<PagedResult<UserRoleMappingResponseDto>>.BadRequestAsync("Valid CompanyId is required.");
            }

            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            var query = context.UserRoleMappings.AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Role)
                .Where(x => x.Status == Status.Active && x.CompanyId == searchDto.CompanyId);

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.Trim();
                query = query.Where(x =>
                    (x.User != null && (x.User.Name.Contains(searchTerm) || x.User.Email.Contains(searchTerm))) ||
                    (x.Role != null && x.Role.Name.Contains(searchTerm))
                );
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var mappings = data.Select(MapToDto).ToList();
            var pagedResult = new PagedResult<UserRoleMappingResponseDto>(mappings, totalCount, pageNumber, pageSize);

            return await Result<PagedResult<UserRoleMappingResponseDto>>.SuccessAsync("User role mappings retrieved successfully.", pagedResult);
        }

        public async Task<Result<UserRoleMappingResponseDto>> GetById(long id)
        {
            var entity = await context.UserRoleMappings.AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<UserRoleMappingResponseDto>.RecordNotFoundAsync("User role mapping not found.");
            }

            return await Result<UserRoleMappingResponseDto>.SuccessAsync("User role mapping retrieved successfully.", MapToDto(entity));
        }

        public async Task<Result<long>> Create(UserRoleMappingRequestDto dto)
        {
            if (dto == null || dto.UserId <= 0 || dto.RoleId <= 0)
            {
                return await Result<long>.BadRequestAsync("Valid UserId and RoleId are required.");
            }

            var user = await context.Users.AsNoTracking()
                .Where(u => u.Id == dto.UserId && u.Status == Status.Active)
                .Select(u => new { u.Id, u.CompanyId, u.IsSuperAdmin })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return await Result<long>.RecordNotFoundAsync("User not found.");
            }

            if (user.IsSuperAdmin || !user.CompanyId.HasValue)
            {
                return await Result<long>.BadRequestAsync("SuperAdmin users cannot be assigned a company role.");
            }

            var role = await context.Roles.AsNoTracking()
                .Where(r => r.Id == dto.RoleId && r.Status == Status.Active)
                .Select(r => new { r.Id, r.CompanyId })
                .FirstOrDefaultAsync();

            if (role == null)
            {
                return await Result<long>.RecordNotFoundAsync("Role not found.");
            }

            if (user.CompanyId.Value != role.CompanyId)
            {
                return await Result<long>.BadRequestAsync("User and Role must belong to the same company.");
            }

            if (currentUserService.IsSuperAdmin && dto.CompanyId is > 0 && dto.CompanyId.Value != role.CompanyId)
            {
                return await Result<long>.BadRequestAsync("User and Role do not belong to the specified CompanyId.");
            }

            var mappingExists = await context.UserRoleMappings.AsNoTracking()
                .AnyAsync(x => x.Status == Status.Active && x.UserId == dto.UserId);

            if (mappingExists)
            {
                return await Result<long>.RecordAlreadyExistAsync("User already has a role assigned.");
            }

            var newEntity = new UserRoleMappingEntity
            {
                CompanyId = role.CompanyId,
                UserId = dto.UserId,
                RoleId = dto.RoleId
            };

            context.UserRoleMappings.Add(newEntity);
            await context.SaveChangesAsync();

            return await Result<long>.SuccessAsync("User role mapping successfully created.", newEntity.Id);
        }

        public async Task<Result<UserRoleMappingResponseDto>> Update(UserRoleMappingRequestDto dto)
        {
            if (dto == null || dto.UserId <= 0 || dto.RoleId <= 0)
            {
                return await Result<UserRoleMappingResponseDto>.BadRequestAsync("Valid UserId and RoleId are required.");
            }

            var entity = await context.UserRoleMappings
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<UserRoleMappingResponseDto>.RecordNotFoundAsync("User role mapping not found.");
            }

            var user = await context.Users.AsNoTracking()
                .Where(u => u.Id == dto.UserId && u.Status == Status.Active)
                .Select(u => new { u.Id, u.CompanyId, u.IsSuperAdmin })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return await Result<UserRoleMappingResponseDto>.RecordNotFoundAsync("User not found.");
            }

            if (user.IsSuperAdmin || !user.CompanyId.HasValue)
            {
                return await Result<UserRoleMappingResponseDto>.BadRequestAsync("SuperAdmin users cannot be assigned a company role.");
            }

            var role = await context.Roles.AsNoTracking()
                .Where(r => r.Id == dto.RoleId && r.Status == Status.Active)
                .Select(r => new { r.Id, r.CompanyId })
                .FirstOrDefaultAsync();

            if (role == null)
            {
                return await Result<UserRoleMappingResponseDto>.RecordNotFoundAsync("Role not found.");
            }

            if (user.CompanyId.Value != role.CompanyId || role.CompanyId != entity.CompanyId)
            {
                return await Result<UserRoleMappingResponseDto>.BadRequestAsync("User, Role, and Mapping must belong to the same company.");
            }

            var mappingExists = await context.UserRoleMappings.AsNoTracking()
                .AnyAsync(x => x.Id != dto.Id && x.Status == Status.Active && x.UserId == dto.UserId);

            if (mappingExists)
            {
                return await Result<UserRoleMappingResponseDto>.RecordAlreadyExistAsync("User already has a role assigned.");
            }

            entity.UserId = dto.UserId;
            entity.RoleId = dto.RoleId;

            context.UserRoleMappings.Update(entity);
            await context.SaveChangesAsync();

            var updatedEntity = await context.UserRoleMappings.AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Role)
                .FirstAsync(x => x.Id == entity.Id);

            return await Result<UserRoleMappingResponseDto>.SuccessAsync("User role mapping successfully updated.", MapToDto(updatedEntity));
        }

        public async Task<Result<bool>> Delete(long id)
        {
            var entity = await context.UserRoleMappings
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<bool>.RecordNotFoundAsync("User role mapping not found.");
            }

            entity.Status = Status.Deleted;

            context.UserRoleMappings.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("User role mapping successfully deleted.", true);
        }

        private static UserRoleMappingResponseDto MapToDto(UserRoleMappingEntity x)
        {
            return new UserRoleMappingResponseDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserName = x.User?.Name ?? string.Empty,
                UserEmail = x.User?.Email ?? string.Empty,
                RoleId = x.RoleId,
                RoleName = x.Role?.Name ?? string.Empty,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            };
        }
    }
}
