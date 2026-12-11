using RigidProAPI.Dtos.Employee;
using RigidProAPI.Dtos.User;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Services;
using RigidProAPI.Shared.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace RigidProAPI.Repositories
{
    public class UsersRepository(AppDbContext context, IConfiguration config, ICurrentUserService currentUserService, IWebHostEnvironment environment) : IUsersRepository
    {
        private readonly AppDbContext context = context;
        private readonly IConfiguration config = config;
        private readonly ICurrentUserService currentUserService = currentUserService;
        private readonly IWebHostEnvironment environment = environment;

        public async Task<Result<bool>> ChangePassword(ChangePasswordRequestDto dto)
        {
            if (dto is null)
                return await Result<bool>.BadRequestAsync("Invalid request.");

            var currentPassword = dto.CurrentPassword;
            if (string.IsNullOrWhiteSpace(currentPassword))
                return await Result<bool>.BadRequestAsync("Current password can not be empty.");

            if (string.IsNullOrWhiteSpace(dto.NewPassword))
                return await Result<bool>.BadRequestAsync("New password can not be empty.");

            if (dto.NewPassword.Length < 6)
                return await Result<bool>.BadRequestAsync("New password must be at least 6 characters long.");

            var confirmPassword = dto.ConfirmPassword;
            if (!string.IsNullOrWhiteSpace(confirmPassword) && dto.NewPassword != confirmPassword)
                return await Result<bool>.BadRequestAsync("New password and confirm password do not match.");

            if (currentPassword == dto.NewPassword)
                return await Result<bool>.BadRequestAsync("New password cannot be the same as current password.");

            long targetUserId = currentUserService.UserId;

            if (targetUserId <= 0)
                return await Result<bool>.BadRequestAsync("User not identified.");

            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Id == targetUserId && u.Status == Status.Active);

            if (user is null)
                return await Result<bool>.RecordNotFoundAsync("User not found.");

            if (!Helper.VerifyPassword(currentPassword, user.Password))
                return await Result<bool>.BadRequestAsync("Current password is incorrect.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("Password changed successfully.", true);
        }

        public async Task<Result<string?>> UpdateProfilePhoto(UpdateProfilePhotoRequestDto dto)
        {
            if (dto?.Image is null || dto.Image.Length == 0)
                return await Result<string?>.BadRequestAsync("Profile photo is required.");

            const int maxFileSize = 300 * 1024; // 300 KB
            string[] allowedFileTypes = [".jpg", ".jpeg", ".png"];
            var fileType = Path.GetExtension(dto.Image.FileName).ToLower();

            if (dto.Image.Length > maxFileSize)
                return await Result<string?>.BadRequestAsync("Image size must be less than 300 KB.");

            if (string.IsNullOrEmpty(fileType) || !allowedFileTypes.Contains(fileType))
                return await Result<string?>.BadRequestAsync("Invalid file type. Allowed types: .jpg, .jpeg, .png");

            long targetUserId = currentUserService.UserId;
            if (targetUserId <= 0)
                return await Result<string?>.BadRequestAsync("User not identified.");

            var user = await context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == targetUserId && u.Status == Status.Active);

            if (user is null)
                return await Result<string?>.RecordNotFoundAsync("User not found.");

            if (!string.IsNullOrEmpty(user.ImagePath))
            {
                Helper.DeleteImage(environment.ContentRootPath, user.ImagePath);
            }

            user.ImagePath = await Helper.SaveImage(environment.ContentRootPath, dto.Image, "Users");
            user.UpdatedOn = DateTime.Now;

            await context.SaveChangesAsync();

            return await Result<string?>.SuccessAsync("Profile photo updated successfully.", user.ImagePath);
        }

        public async Task<Result<UserInfoResponseDto>> GetUserInfo()
        {
            long targetUserId = currentUserService.UserId;
            if (targetUserId <= 0)
                return await Result<UserInfoResponseDto>.BadRequestAsync("User not identified.");

            var user = await context.Users
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.Id == targetUserId && u.Status == Status.Active);

            if (user is null)
                return await Result<UserInfoResponseDto>.RecordNotFoundAsync("User not found.");

            EmployeeResponseDto? employeeDto = null;
            if (user.Employee is not null && user.Employee.Status == Status.Active)
            {
                var emp = user.Employee;
                employeeDto = new EmployeeResponseDto
                {
                    Id = emp.Id,
                    EmployeeCode = emp.EmployeeCode,
                    Name = emp.Name,
                    FatherName = emp.FatherName,
                    NidNo = emp.NidNo,
                    Email = emp.Email,
                    Mobile = emp.Mobile,
                    DateOfBirth = emp.DateOfBirth,
                    MaritalStatus = emp.MaritalStatus,
                    Religion = emp.Religion,
                    Designation = emp.Designation,
                    AcademicQualification = emp.AcademicQualification,
                    PresentAddress = emp.PresentAddress,
                    PermanentAddress = emp.PermanentAddress,
                    JoiningDate = emp.JoiningDate,
                    Salary = emp.Salary,
                    ImagePath = emp.ImagePath,
                    NidImagePath = emp.NidImagePath,
                    IsUser = true,
                    CreatedOn = emp.CreatedOn,
                    UpdatedOn = emp.UpdatedOn,
                    CreatedBy = emp.CreatedBy,
                    UpdatedBy = emp.UpdatedBy,
                    Status = emp.Status
                };
            }

            var response = new UserInfoResponseDto
            {
                User = MapToDto(user),
                Employee = employeeDto
            };

            return await Result<UserInfoResponseDto>.SuccessAsync("User info retrieved successfully.", response);
        }

        public async Task<Result<long>> Create(UserRequestDto dto)
        {
            if (dto is null)
                return await Result<long>.BadRequestAsync($"Invalid request.");

            if (dto.UserName == string.Empty || dto.Password == string.Empty)
                return await Result<long>.BadRequestAsync($"Username or Password can not be empty.");

            var isValidEmail = Helper.IsValidEmail(dto.Email);
            if (isValidEmail == false)
                return await Result<long>.BadRequestAsync($"Please provide valid email address.");

            var existingUser = await context.Users.IgnoreQueryFilters().AsNoTracking()
                .Where(x => x.UserName == dto.UserName || x.Email == dto.Email)
                .Select(x => new { x.UserName, x.Email })
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                if (existingUser.UserName == dto.UserName)
                    return await Result<long>.BadRequestAsync("Username already taken.");

                if (existingUser.Email == dto.Email)
                    return await Result<long>.BadRequestAsync("Email already taken.");
            }

            long targetCompanyId = currentUserService.IsSuperAdmin && dto.CompanyId is > 0
                ? dto.CompanyId.Value
                : currentUserService.CompanyId ?? 0;

            if (targetCompanyId <= 0)
                return await Result<long>.BadRequestAsync("CompanyId is required.");

            if (dto.EmployeeId.HasValue && dto.EmployeeId.Value > 0)
            {
                var employeeExists = await context.Employees.IgnoreQueryFilters().AsNoTracking()
                    .AnyAsync(x => x.Id == dto.EmployeeId.Value && x.CompanyId == targetCompanyId && x.Status == Status.Active);
                if (!employeeExists)
                    return await Result<long>.BadRequestAsync("Employee not found in this company.");
            }

            // BCrypt.HashPassword generates a random salt and incorporates it into the hash string
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var newEntity = new UserEntity
            {
                CompanyId = targetCompanyId,
                Name = dto.Name,
                Email = dto.Email,
                UserName = dto.UserName,
                Password = passwordHash,
                EmployeeId = dto.EmployeeId,
                CreatedOn = DateTime.Now,
                UpdatedOn = DateTime.Now,
                Status = Status.Active
            };

            context.Users.Add(newEntity);
            await context.SaveChangesAsync();

            return await Result<long>.SuccessAsync($"User successfully created.", newEntity.Id);
        }

        public async Task<Result<UserDto>> Update(UserRequestDto dto)
        {
            if (dto is null || dto.Id <= 0)
                return await Result<UserDto>.BadRequestAsync("Invalid request.");

            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Name))
                return await Result<UserDto>.BadRequestAsync("Name and UserName cannot be empty.");

            if (!Helper.IsValidEmail(dto.Email))
                return await Result<UserDto>.BadRequestAsync("Please provide valid email address.");

            var entity = await context.Users
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.Status == Status.Active);

            if (entity == null)
                return await Result<UserDto>.RecordNotFoundAsync("User not found.");

            if (!currentUserService.IsSuperAdmin && currentUserService.CompanyId != entity.CompanyId)
                return await Result<UserDto>.ErrorAsync("You are not authorized to update users of another company.", (int)HttpStatusCode.Forbidden);

            var existingUser = await context.Users.IgnoreQueryFilters().AsNoTracking()
                .Where(x => x.Id != dto.Id && (x.UserName == dto.UserName || x.Email == dto.Email))
                .Select(x => new { x.UserName, x.Email })
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                if (existingUser.UserName == dto.UserName)
                    return await Result<UserDto>.BadRequestAsync("Username already taken.");

                if (existingUser.Email == dto.Email)
                    return await Result<UserDto>.BadRequestAsync("Email already taken.");
            }

            if (dto.EmployeeId.HasValue && dto.EmployeeId.Value > 0)
            {
                var employeeExists = await context.Employees.IgnoreQueryFilters().AsNoTracking()
                    .AnyAsync(x => x.Id == dto.EmployeeId.Value && x.CompanyId == entity.CompanyId && x.Status == Status.Active);
                if (!employeeExists)
                    return await Result<UserDto>.BadRequestAsync("Employee not found in this company.");
            }

            entity.Name = dto.Name.Trim();
            entity.Email = dto.Email.Trim();
            entity.UserName = dto.UserName.Trim();
            entity.EmployeeId = dto.EmployeeId;
            entity.UpdatedOn = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                entity.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            context.Users.Update(entity);
            await context.SaveChangesAsync();

            return await Result<UserDto>.SuccessAsync("User successfully updated.", MapToDto(entity));
        }

        public async Task<Result<bool>> Delete(long id)
        {
            var entity = await context.Users
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
                return await Result<bool>.RecordNotFoundAsync("User not found.");

            if (!currentUserService.IsSuperAdmin && currentUserService.CompanyId != entity.CompanyId)
                return await Result<bool>.ErrorAsync("You are not authorized to delete users of another company.", (int)HttpStatusCode.Forbidden);

            entity.Status = Status.Deleted;
            entity.UpdatedOn = DateTime.Now;

            context.Users.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("User successfully deleted.", true);
        }

        public async Task<Result<PagedResult<UserDto>>> GetAllUsers(UserSearchDto searchDto)
        {
            if (searchDto.CompanyId <= 0)
                return await Result<PagedResult<UserDto>>.BadRequestAsync("Valid CompanyId is required.");

            if (!currentUserService.IsSuperAdmin && currentUserService.CompanyId != searchDto.CompanyId)
                return await Result<PagedResult<UserDto>>.ErrorAsync("You are not authorized to view users of another company.", (int)HttpStatusCode.Forbidden);

            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            var query = context.Users.AsNoTracking()
                .Where(x => x.Status == Status.Active && x.CompanyId == searchDto.CompanyId);

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.Trim();
                query = query.Where(x =>
                    x.Name.Contains(searchTerm) ||
                    x.Email.Contains(searchTerm) ||
                    (x.UserName != null && x.UserName.Contains(searchTerm))
                );
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var users = data.Select(MapToDto).ToList();
            var pagedResult = new PagedResult<UserDto>(users, totalCount, pageNumber, pageSize);

            return await Result<PagedResult<UserDto>>.SuccessAsync("Users retrieved successfully.", pagedResult);
        }

        private static UserDto MapToDto(UserEntity x)
        {
            return new UserDto
            {
                Id = x.Id,
                CompanyId = x.CompanyId,
                EmployeeId = x.EmployeeId,
                IsSuperAdmin = x.IsSuperAdmin,
                Name = x.Name,
                Email = x.Email,
                UserName = x.UserName,
                ImagePath = x.ImagePath,
                Password = x.Password,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            };
        }

        public async Task<Result<List<UserDto>>> GetAllUsers(long companyId)
        {
            if (companyId <= 0)
                return await Result<List<UserDto>>.BadRequestAsync("Valid CompanyId is required.");

            if (!currentUserService.IsSuperAdmin && currentUserService.CompanyId != companyId)
                return await Result<List<UserDto>>.ErrorAsync("You are not authorized to view users of another company.", (int)HttpStatusCode.Forbidden);

            var data = await context.Users.AsNoTracking()
                .Where(x => x.Status == Status.Active && x.CompanyId == companyId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var users = data.Select(MapToDto).ToList();

            return await Result<List<UserDto>>.SuccessAsync("", users);
        }

        public async Task<Result<LoginResponseDto>> Login(LoginRequestDto dto)
        {
            var user = await context.Users
                .IgnoreQueryFilters()
                .Include(u => u.Company)
                .Include(u => u.UserRoleMappings.Where(m => m.Status == Status.Active))
                    .ThenInclude(m => m.Role)
                .FirstOrDefaultAsync(u => (u.UserName == dto.UserName || u.Email == dto.UserName) && u.Status == Status.Active);

            if (user == null || !Helper.VerifyPassword(dto.Password, user.Password))
                return await Result<LoginResponseDto>.ErrorAsync($"Please provide valid credentials.", (int)HttpStatusCode.Unauthorized);

            if (!user.IsSuperAdmin && (user.Company == null || user.Company.Status != Status.Active))
                return await Result<LoginResponseDto>.ErrorAsync($"Company account is inactive.", (int)HttpStatusCode.Unauthorized);

            var activeRole = user.UserRoleMappings
                .Where(m => m.CompanyId == user.CompanyId && m.Role != null && m.Role.Status == Status.Active)
                .Select(m => m.Role)
                .FirstOrDefault();

            long? roleId = activeRole?.Id;
            string? roleName = activeRole?.Name;

            // Generate JWT
            var token = GenerateJwtToken(user, roleId, roleName);

            var response = new LoginResponseDto
            {
                Token = token,
                ExpiresIn = 30,
                User = new UserLoginResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    RoleId = roleId,
                    RoleName = roleName,
                    EmployeeId = user.EmployeeId,
                    CompanyId = user.CompanyId,
                    CompanyName = user.Company?.Name,
                    IsSuperAdmin = user.IsSuperAdmin,
                    ImagePath = user.ImagePath
                }
            };

            return await Result<LoginResponseDto>.SuccessAsync("", response);
        }

        private string GenerateJwtToken(UserEntity user, long? roleId, string? roleName)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim("UserId", user.Id.ToString()),
                new Claim("IsSuperAdmin", user.IsSuperAdmin.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName ?? user.Name),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (user.CompanyId.HasValue)
            {
                claims.Add(new Claim("CompanyId", user.CompanyId.Value.ToString()));
            }

            if (roleId.HasValue)
            {
                claims.Add(new Claim("RoleId", roleId.Value.ToString()));
            }

            if (!string.IsNullOrWhiteSpace(roleName))
            {
                claims.Add(new Claim("RoleName", roleName));
            }

            if (user.EmployeeId.HasValue)
            {
                claims.Add(new Claim("EmployeeId", user.EmployeeId.Value.ToString()));
            }

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}