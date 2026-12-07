using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.Common;
using RigidProAPI.Dtos.Company;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Services;
using RigidProAPI.Shared.Utilities;

namespace RigidProAPI.Repositories
{
    public class CompanyRepository(AppDbContext context, ICurrentUserService currentUserService, IWebHostEnvironment environment) : ICompanyRepository
    {
        private readonly AppDbContext context = context;
        private readonly ICurrentUserService currentUserService = currentUserService;
        private readonly IWebHostEnvironment environment = environment;

        public async Task<Result<PagedResult<CompanyResponseDto>>> GetAll(CompanySearchDto searchDto)
        {
            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            var query = context.Companies.AsNoTracking()
                .Where(x => x.Status == Status.Active);

            if (!currentUserService.IsSuperAdmin)
            {
                if (!currentUserService.CompanyId.HasValue)
                    return await Result<PagedResult<CompanyResponseDto>>.BadRequestAsync("Company not identified.");

                query = query.Where(x => x.Id == currentUserService.CompanyId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var term = searchDto.SearchTerm.Trim();
                query = query.Where(x =>
                    x.Name.Contains(term) ||
                    (x.CompanyCode != null && x.CompanyCode.Contains(term)) ||
                    x.Email.Contains(term));
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var items = data.Select(MapToDto).ToList();
            var pagedResult = new PagedResult<CompanyResponseDto>(items, totalCount, pageNumber, pageSize);

            return await Result<PagedResult<CompanyResponseDto>>.SuccessAsync("Companies retrieved successfully.", pagedResult);
        }

        public async Task<Result<List<CompanyResponseDto>>> GetAllCompanies()
        {
            var query = context.Companies.AsNoTracking()
                .Where(x => x.Status == Status.Active);

            if (!currentUserService.IsSuperAdmin)
            {
                if (!currentUserService.CompanyId.HasValue)
                    return await Result<List<CompanyResponseDto>>.BadRequestAsync("Company not identified.");

                query = query.Where(x => x.Id == currentUserService.CompanyId.Value);
            }

            var data = await query
                .OrderBy(x => x.Name)
                .ToListAsync();

            var items = data.Select(MapToDto).ToList();

            return await Result<List<CompanyResponseDto>>.SuccessAsync("Companies retrieved successfully.", items);
        }

        public async Task<Result<CompanyResponseDto>> GetById(long id)
        {
            if (!currentUserService.IsSuperAdmin && currentUserService.CompanyId != id)
                return await Result<CompanyResponseDto>.RecordNotFoundAsync("Company not found.");

            var entity = await context.Companies.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
                return await Result<CompanyResponseDto>.RecordNotFoundAsync("Company not found.");

            return await Result<CompanyResponseDto>.SuccessAsync("Company retrieved successfully.", MapToDto(entity));
        }

        public async Task<Result<long>> Create(CompanyRequestDto dto)
        {
            if (!currentUserService.IsSuperAdmin)
                return await Result<long>.BadRequestAsync("Only SuperAdmin can create a company.");

            const long maxFileSize = 300 * 1024; // 300 KB
            string[] allowedFileTypes = [".jpg", ".jpeg", ".png"];

            if (dto == null)
                return await Result<long>.BadRequestAsync("Invalid request data.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return await Result<long>.BadRequestAsync("Company name is required.");

            if (!Helper.IsValidEmail(dto.Email))
                return await Result<long>.BadRequestAsync("Please provide a valid company email address.");

            if (!string.IsNullOrWhiteSpace(dto.CompanyCode))
            {
                var codeExists = await context.Companies.AsNoTracking()
                    .AnyAsync(x => x.CompanyCode == dto.CompanyCode.Trim() && x.Status == Status.Active);

                if (codeExists)
                    return await Result<long>.BadRequestAsync("Company code already exists.");
            }

            if (dto.Logo != null)
            {
                var fileType = Path.GetExtension(dto.Logo.FileName).ToLower();

                if (dto.Logo.Length > maxFileSize)
                    return await Result<long>.BadRequestAsync("Logo size must be less than 300 KB.");

                if (string.IsNullOrEmpty(fileType) || !allowedFileTypes.Contains(fileType))
                    return await Result<long>.BadRequestAsync("Invalid file type. Allowed types: .jpg, .jpeg, .png");
            }

            bool createAdminUser = !string.IsNullOrWhiteSpace(dto.AdminUserName) || !string.IsNullOrWhiteSpace(dto.AdminPassword);
            string adminEmail = string.IsNullOrWhiteSpace(dto.AdminEmail) ? dto.Email.Trim() : dto.AdminEmail.Trim();

            if (createAdminUser)
            {
                if (string.IsNullOrWhiteSpace(dto.AdminUserName) || string.IsNullOrWhiteSpace(dto.AdminPassword))
                    return await Result<long>.BadRequestAsync("Both AdminUserName and AdminPassword are required when creating an admin user.");

                if (!Helper.IsValidEmail(adminEmail))
                    return await Result<long>.BadRequestAsync("Please provide a valid admin email address.");

                var existingUser = await context.Users.IgnoreQueryFilters().AsNoTracking()
                    .Where(x => x.UserName == dto.AdminUserName.Trim() || x.Email == adminEmail)
                    .Select(x => new { x.UserName, x.Email })
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    if (existingUser.UserName == dto.AdminUserName.Trim())
                        return await Result<long>.BadRequestAsync("Admin username already taken.");

                    if (existingUser.Email == adminEmail)
                        return await Result<long>.BadRequestAsync("Admin email already taken.");
                }
            }

            string? logoPath = null;
            if (dto.Logo != null)
            {
                logoPath = await Helper.SaveImage(environment.ContentRootPath, dto.Logo, "Companies");
            }

            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var company = new CompanyEntity
                {
                    Name = dto.Name.Trim(),
                    CompanyCode = string.IsNullOrWhiteSpace(dto.CompanyCode) ? null : dto.CompanyCode.Trim(),
                    Email = dto.Email.Trim(),
                    Phone = dto.Phone?.Trim(),
                    Address = dto.Address?.Trim(),
                    LogoPath = logoPath
                };

                context.Companies.Add(company);
                await context.SaveChangesAsync();

                // Seed default Admin role for the new company
                var adminRole = new RoleEntity
                {
                    CompanyId = company.Id,
                    Name = "Admin",
                    Description = "Default Company Administrator"
                };

                context.Roles.Add(adminRole);
                await context.SaveChangesAsync();

                // Seed permissions for all active global SecurityManus (excluding SuperAdmin-only menus)
                var excludedMenuNames = new[]
                {
                    "Companies",
                    "Users",
                    "Roles",
                    "User Role Mappings",
                    "Security Manus",
                    "Role Permissions"
                };

                var globalMenuIds = await context.SecurityManus.AsNoTracking()
                    .Where(m => m.Status == Status.Active && !excludedMenuNames.Contains(m.ManuName))
                    .Select(m => m.Id)
                    .ToListAsync();

                if (globalMenuIds.Count > 0)
                {
                    var permissions = globalMenuIds.Select(menuId => new SecurityRolePermissionEntity
                    {
                        CompanyId = company.Id,
                        RoleId = adminRole.Id,
                        SecurityManuId = menuId,
                        IsView = true,
                        IsInsert = true,
                        IsModify = true,
                        IsDelete = true,
                        IsReport = true,
                        IsApproval = true
                    });

                    context.SecurityRolePermissions.AddRange(permissions);
                    await context.SaveChangesAsync();
                }

                // Optionally create initial Company Admin user
                if (createAdminUser)
                {
                    var adminUser = new UserEntity
                    {
                        CompanyId = company.Id,
                        Name = string.IsNullOrWhiteSpace(dto.AdminName) ? $"{company.Name} Admin" : dto.AdminName.Trim(),
                        Email = adminEmail,
                        UserName = dto.AdminUserName!.Trim(),
                        Password = BCrypt.Net.BCrypt.HashPassword(dto.AdminPassword!)
                    };

                    context.Users.Add(adminUser);
                    await context.SaveChangesAsync();

                    var mapping = new UserRoleMappingEntity
                    {
                        CompanyId = company.Id,
                        UserId = adminUser.Id,
                        RoleId = adminRole.Id
                    };

                    context.UserRoleMappings.Add(mapping);
                    await context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                return await Result<long>.SuccessAsync("Company successfully created.", company.Id);
            }
            catch
            {
                await transaction.RollbackAsync();
                if (!string.IsNullOrEmpty(logoPath))
                {
                    Helper.DeleteImage(environment.ContentRootPath, logoPath);
                }
                throw;
            }
        }

        public async Task<Result<CompanyResponseDto>> Update(CompanyRequestDto dto)
        {
            if (!currentUserService.IsSuperAdmin)
                return await Result<CompanyResponseDto>.BadRequestAsync("Only SuperAdmin can update a company info.");

            const long maxFileSize = 300 * 1024; // 300 KB
            string[] allowedFileTypes = [".jpg", ".jpeg", ".png"];

            if (dto == null || dto.Id <= 0)
                return await Result<CompanyResponseDto>.BadRequestAsync("Invalid request data.");

            if (!currentUserService.IsSuperAdmin && currentUserService.CompanyId != dto.Id)
                return await Result<CompanyResponseDto>.RecordNotFoundAsync("Company not found.");

            var entity = await context.Companies
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.Status == Status.Active);

            if (entity == null)
                return await Result<CompanyResponseDto>.RecordNotFoundAsync("Company not found.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return await Result<CompanyResponseDto>.BadRequestAsync("Company name is required.");

            if (!Helper.IsValidEmail(dto.Email))
                return await Result<CompanyResponseDto>.BadRequestAsync("Please provide a valid company email address.");

            if (!string.IsNullOrWhiteSpace(dto.CompanyCode))
            {
                var codeExists = await context.Companies.AsNoTracking()
                    .AnyAsync(x => x.Id != dto.Id && x.CompanyCode == dto.CompanyCode.Trim() && x.Status == Status.Active);

                if (codeExists)
                    return await Result<CompanyResponseDto>.BadRequestAsync("Company code already exists.");
            }

            if (dto.Logo != null)
            {
                var fileType = Path.GetExtension(dto.Logo.FileName).ToLower();

                if (dto.Logo.Length > maxFileSize)
                    return await Result<CompanyResponseDto>.BadRequestAsync("Logo size must be less than 300 KB.");

                if (string.IsNullOrEmpty(fileType) || !allowedFileTypes.Contains(fileType))
                    return await Result<CompanyResponseDto>.BadRequestAsync("Invalid file type. Allowed types: .jpg, .jpeg, .png");

                if (!string.IsNullOrEmpty(entity.LogoPath))
                {
                    Helper.DeleteImage(environment.ContentRootPath, entity.LogoPath);
                }

                entity.LogoPath = await Helper.SaveImage(environment.ContentRootPath, dto.Logo, "Companies");
            }

            entity.Name = dto.Name.Trim();
            entity.CompanyCode = string.IsNullOrWhiteSpace(dto.CompanyCode) ? null : dto.CompanyCode.Trim();
            entity.Email = dto.Email.Trim();
            entity.Phone = dto.Phone?.Trim();
            entity.Address = dto.Address?.Trim();

            context.Companies.Update(entity);
            await context.SaveChangesAsync();

            return await Result<CompanyResponseDto>.SuccessAsync("Company successfully updated.", MapToDto(entity));
        }

        public async Task<Result<bool>> Delete(long id)
        {
            if (!currentUserService.IsSuperAdmin)
                return await Result<bool>.BadRequestAsync("Only SuperAdmin can delete a company.");

            var entity = await context.Companies
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
                return await Result<bool>.RecordNotFoundAsync("Company not found.");

            if (!string.IsNullOrEmpty(entity.LogoPath))
            {
                Helper.DeleteImage(environment.ContentRootPath, entity.LogoPath);
            }

            entity.LogoPath = null;
            entity.Status = Status.Deleted;
            context.Companies.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("Company successfully deleted.", true);
        }

        private static CompanyResponseDto MapToDto(CompanyEntity x)
        {
            return new CompanyResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                CompanyCode = x.CompanyCode,
                Email = x.Email,
                Phone = x.Phone,
                Address = x.Address,
                LogoPath = x.LogoPath,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            };
        }
    }
}
