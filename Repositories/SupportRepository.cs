using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.Support;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Services;
using RigidProAPI.Shared.Utilities;

namespace RigidProAPI.Repositories
{
    public class SupportRepository(
        AppDbContext context,
        IWebHostEnvironment environment,
        ICurrentUserService currentUserService) : ISupportRepository
    {
        private readonly AppDbContext context = context;
        private readonly IWebHostEnvironment environment = environment;
        private readonly ICurrentUserService currentUserService = currentUserService;

        private const long MaxImageSizeBytes = 300 * 1024; // 300 KB
        private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png"];

        public async Task<Result<PagedResult<SupportResponseDto>>> GetAllForAdmin(SupportSearchDto searchDto)
        {
            var query = BaseSupportQuery();

            if (searchDto.CompanyId is > 0)
            {
                query = query.Where(x => x.CompanyId == searchDto.CompanyId.Value);
            }

            return await GetPagedSupportsAsync(query, searchDto);
        }

        public async Task<Result<PagedResult<SupportResponseDto>>> GetAllForUser(SupportSearchDto searchDto)
        {
            var query = BaseSupportQuery()
                .Where(x => x.UserId == currentUserService.UserId);

            return await GetPagedSupportsAsync(query, searchDto);
        }

        public async Task<Result<SupportResponseDto>> GetById(long id)
        {
            var entity = await BaseSupportQuery()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
            {
                return await Result<SupportResponseDto>.RecordNotFoundAsync("Support ticket not found.");
            }

            if (!currentUserService.IsSuperAdmin && entity.UserId != currentUserService.UserId)
            {
                return await Result<SupportResponseDto>.ErrorAsync(
                    "You are not authorized to view this support ticket.",
                    StatusCodes.Status403Forbidden);
            }

            return await Result<SupportResponseDto>.SuccessAsync("Support ticket retrieved successfully.", MapToDto(entity));
        }

        public async Task<Result<long>> Create(SupportRequestDto dto)
        {
            if (dto == null)
            {
                return await Result<long>.BadRequestAsync("Invalid request data.");
            }

            if (currentUserService.UserId <= 0)
            {
                return await Result<long>.BadRequestAsync("Invalid user.");
            }

            if (currentUserService.CompanyId is null or <= 0)
            {
                return await Result<long>.BadRequestAsync("CompanyId is required to create a support ticket.");
            }

            if (string.IsNullOrWhiteSpace(dto.Subject))
            {
                return await Result<long>.BadRequestAsync("Subject is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                return await Result<long>.BadRequestAsync("Description is required.");
            }

            var (imageError, imagePath) = await ValidateAndSaveImageAsync(dto.Image);
            if (imageError != null)
            {
                return await Result<long>.BadRequestAsync(imageError);
            }

            var newEntity = new SupportEntity
            {
                CompanyId = currentUserService.CompanyId.Value,
                UserId = currentUserService.UserId,
                Subject = dto.Subject.Trim(),
                Description = dto.Description.Trim(),
                ImagePath = imagePath,
                TicketStatus = SupportTicketStatus.Open
            };

            context.Supports.Add(newEntity);
            await context.SaveChangesAsync();

            return await Result<long>.SuccessAsync("Support ticket created successfully.", newEntity.Id);
        }

        public async Task<Result<SupportResponseDto>> Update(SupportRequestDto dto)
        {
            if (dto == null || dto.Id <= 0)
            {
                return await Result<SupportResponseDto>.BadRequestAsync("Invalid request data.");
            }

            var entity = await context.Supports
                .Include(x => x.Company)
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<SupportResponseDto>.RecordNotFoundAsync("Support ticket not found.");
            }

            var isSuperAdmin = currentUserService.IsSuperAdmin;
            if (!isSuperAdmin && entity.UserId != currentUserService.UserId)
            {
                return await Result<SupportResponseDto>.ErrorAsync(
                    "You are not authorized to update this support ticket.",
                    StatusCodes.Status403Forbidden);
            }

            if (!isSuperAdmin && entity.TicketStatus != SupportTicketStatus.Open)
            {
                return await Result<SupportResponseDto>.BadRequestAsync("Only open support tickets can be updated.");
            }

            if (!string.IsNullOrWhiteSpace(dto.Subject))
            {
                entity.Subject = dto.Subject.Trim();
            }

            if (!string.IsNullOrWhiteSpace(dto.Description))
            {
                entity.Description = dto.Description.Trim();
            }

            if (dto.Image != null)
            {
                var (imageError, newImagePath) = await ValidateAndSaveImageAsync(dto.Image);
                if (imageError != null)
                {
                    return await Result<SupportResponseDto>.BadRequestAsync(imageError);
                }

                if (!string.IsNullOrEmpty(entity.ImagePath))
                {
                    Helper.DeleteImage(environment.ContentRootPath, entity.ImagePath);
                }

                entity.ImagePath = newImagePath;
            }

            if (isSuperAdmin)
            {
                if (dto.TicketStatus.HasValue)
                {
                    entity.TicketStatus = dto.TicketStatus.Value;
                    if ((dto.TicketStatus.Value == SupportTicketStatus.Resolved ||
                         dto.TicketStatus.Value == SupportTicketStatus.Closed) &&
                        !entity.ResolvedOn.HasValue)
                    {
                        entity.ResolvedOn = DateTime.Now;
                    }
                }

                if (dto.AdminRemarks != null)
                {
                    entity.AdminRemarks = dto.AdminRemarks.Trim();
                }
            }

            context.Supports.Update(entity);
            await context.SaveChangesAsync();

            return await Result<SupportResponseDto>.SuccessAsync("Support ticket updated successfully.", MapToDto(entity));
        }

        public async Task<Result<bool>> Delete(long id)
        {
            var entity = await context.Supports
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<bool>.RecordNotFoundAsync("Support ticket not found.");
            }

            if (!currentUserService.IsSuperAdmin && entity.UserId != currentUserService.UserId)
            {
                return await Result<bool>.ErrorAsync(
                    "You are not authorized to delete this support ticket.",
                    StatusCodes.Status403Forbidden);
            }

            if (!string.IsNullOrEmpty(entity.ImagePath))
            {
                Helper.DeleteImage(environment.ContentRootPath, entity.ImagePath);
                entity.ImagePath = null;
            }

            entity.Status = Status.Deleted;
            context.Supports.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("Support ticket deleted successfully.", true);
        }

        private IQueryable<SupportEntity> BaseSupportQuery()
        {
            return context.Supports.AsNoTracking()
                .Include(x => x.Company)
                .Include(x => x.User)
                .Where(x => x.Status == Status.Active);
        }

        private static async Task<Result<PagedResult<SupportResponseDto>>> GetPagedSupportsAsync(
            IQueryable<SupportEntity> query,
            SupportSearchDto searchDto)
        {
            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            if (searchDto.TicketStatus.HasValue)
            {
                query = query.Where(x => x.TicketStatus == searchDto.TicketStatus.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.Trim();
                query = query.Where(x =>
                    x.Subject.Contains(searchTerm) ||
                    x.Description.Contains(searchTerm) ||
                    (x.Company != null && x.Company.Name.Contains(searchTerm)) ||
                    (x.User != null && x.User.Name.Contains(searchTerm)));
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var items = data.Select(MapToDto).ToList();
            var pagedResult = new PagedResult<SupportResponseDto>(items, totalCount, pageNumber, pageSize);

            return await Result<PagedResult<SupportResponseDto>>.SuccessAsync(
                "Support tickets retrieved successfully.",
                pagedResult);
        }

        private async Task<(string? Error, string? ImagePath)> ValidateAndSaveImageAsync(IFormFile? image)
        {
            if (image == null)
            {
                return (null, null);
            }

            var fileType = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (image.Length > MaxImageSizeBytes)
            {
                return ("Image size must be less than 300 KB.", null);
            }

            if (string.IsNullOrEmpty(fileType) || !AllowedImageExtensions.Contains(fileType))
            {
                return ("Invalid file type. Allowed types: .jpg, .jpeg, .png", null);
            }

            var imagePath = await Helper.SaveImage(environment.ContentRootPath, image, "Supports");
            return (null, imagePath);
        }

        private static SupportResponseDto MapToDto(SupportEntity x)
        {
            return new SupportResponseDto
            {
                Id = x.Id,
                CompanyId = x.CompanyId,
                CompanyName = x.Company?.Name,
                UserId = x.UserId,
                UserName = x.User?.Name,
                Subject = x.Subject,
                Description = x.Description,
                ImagePath = x.ImagePath,
                TicketStatus = x.TicketStatus.GetEnumDescription(),
                AdminRemarks = x.AdminRemarks,
                ResolvedOn = x.ResolvedOn,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            };
        }
    }
}
