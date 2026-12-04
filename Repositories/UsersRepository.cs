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
    public class UsersRepository(AppDbContext context, IConfiguration config, ICurrentUserService currentUserService) : IUsersRepository
    {
        private readonly AppDbContext context = context;
        private readonly IConfiguration config = config;
        private readonly ICurrentUserService currentUserService = currentUserService;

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

        public async Task<Result<List<UserDto>>> GetAllUsers()
        {
            var data = await context.Users.AsNoTracking()
                .Where(x => x.Status == Status.Active).ToListAsync();

            var users = data.Select(x => new UserDto
            {
                Id = x.Id,
                CompanyId = x.CompanyId,
                IsSuperAdmin = x.IsSuperAdmin,
                Name = x.Name,
                Email = x.Email,
                UserName = x.UserName,
                Password = x.Password,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            }).ToList();

            return await Result<List<UserDto>>.SuccessAsync("", users);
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

            var users = data.Select(x => new UserDto
            {
                Id = x.Id,
                CompanyId = x.CompanyId,
                IsSuperAdmin = x.IsSuperAdmin,
                Name = x.Name,
                Email = x.Email,
                UserName = x.UserName,
                Password = x.Password,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            }).ToList();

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
                    IsSuperAdmin = user.IsSuperAdmin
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