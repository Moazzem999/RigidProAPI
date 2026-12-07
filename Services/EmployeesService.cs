using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.Employee;
using RigidProAPI.Dtos.User;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class EmployeesService(
        IEmployeesRepository employeesRepository,
        IUsersService usersService,
        AppDbContext context) : IEmployeesService
    {
        private readonly IEmployeesRepository employeesRepository = employeesRepository;
        private readonly IUsersService usersService = usersService;
        private readonly AppDbContext context = context;

        public async Task<Result<PagedResult<EmployeeResponseDto>>> GetAll(EmployeeSearchDto searchDto)
        {
            return await employeesRepository.GetAll(searchDto);
        }

        public async Task<Result<EmployeeResponseDto>> GetById(long id)
        {
            return await employeesRepository.GetById(id);
        }

        public async Task<Result<List<EmployeeResponseDto>>> GetByName(string name)
        {
            return await employeesRepository.GetByName(name);
        }

        public async Task<Result<long>> Create(EmployeeRequestDto dto)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var employeeResult = await employeesRepository.Create(dto);
                if (!employeeResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return employeeResult;
                }

                if (dto.IsUser)
                {
                    var userResult = await CreateUserForEmployeeAsync(dto, employeeResult.Data);
                    if (!userResult.Succeeded)
                    {
                        await transaction.RollbackAsync();
                        return await Result<long>.ErrorAsync(userResult.Message, userResult.StatusCode);
                    }
                }

                await transaction.CommitAsync();
                return employeeResult;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return await Result<long>.ErrorAsync($"Failed to create employee: {ex.Message}", StatusCodes.Status500InternalServerError, ex);
            }
        }

        public async Task<Result<EmployeeResponseDto>> Update(EmployeeRequestDto dto)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var employeeResult = await employeesRepository.Update(dto);
                if (!employeeResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return employeeResult;
                }

                var existingUser = await context.Users
                    .FirstOrDefaultAsync(u => u.EmployeeId == dto.Id);

                if (dto.IsUser)
                {
                    if (existingUser == null)
                    {
                        var userResult = await CreateUserForEmployeeAsync(dto, dto.Id);
                        if (!userResult.Succeeded)
                        {
                            await transaction.RollbackAsync();
                            return await Result<EmployeeResponseDto>.ErrorAsync(userResult.Message, userResult.StatusCode);
                        }
                    }
                    else if (existingUser.Status != Status.Active)
                    {
                        existingUser.Status = Status.Active;
                        existingUser.UpdatedOn = DateTime.Now;
                        context.Users.Update(existingUser);
                        await context.SaveChangesAsync();
                    }
                }
                else if (existingUser != null && existingUser.Status == Status.Active)
                {
                    existingUser.Status = Status.Deleted;
                    existingUser.UpdatedOn = DateTime.Now;
                    context.Users.Update(existingUser);
                    await context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                if (employeeResult.Data != null)
                {
                    employeeResult.Data.IsUser = dto.IsUser;
                }
                return employeeResult;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return await Result<EmployeeResponseDto>.ErrorAsync($"Failed to update employee: {ex.Message}", StatusCodes.Status500InternalServerError, ex);
            }
        }

        private async Task<Result<long>> CreateUserForEmployeeAsync(EmployeeRequestDto dto, long employeeId)
        {
            var userDto = new UserRequestDto
            {
                Name = dto.Name,
                Email = dto.Email,
                UserName = dto.Email,
                Password = dto.Email,
                EmployeeId = employeeId
            };

            var userResult = await usersService.Create(userDto);
            if (!userResult.Succeeded)
            {
                return userResult;
            }

            var employeeRole = await context.Roles
                .FirstOrDefaultAsync(r => r.Name == "Employee" && r.Status == Status.Active);

            if (employeeRole == null)
            {
                employeeRole = new RoleEntity
                {
                    Name = "Employee",
                    Description = "Employee role (auto Created)"
                };

                context.Roles.Add(employeeRole);
                await context.SaveChangesAsync();
            }

            var userRoleMapping = new UserRoleMappingEntity
            {
                UserId = userResult.Data,
                RoleId = employeeRole.Id
            };

            context.UserRoleMappings.Add(userRoleMapping);
            await context.SaveChangesAsync();

            return userResult;
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await employeesRepository.Delete(id);
        }
    }
}
