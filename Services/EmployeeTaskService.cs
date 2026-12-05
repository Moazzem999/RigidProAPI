using RigidProAPI.Dtos.EmployeeTask;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class EmployeeTaskService(IEmployeeTaskRepository employeeTaskRepository) : IEmployeeTaskService
    {
        private readonly IEmployeeTaskRepository employeeTaskRepository = employeeTaskRepository;

        public async Task<Result<PagedResult<EmployeeTaskResponseDto>>> GetAll(EmployeeTaskSearchDto searchDto)
        {
            return await employeeTaskRepository.GetAll(searchDto);
        }

        public async Task<Result<EmployeeTaskResponseDto>> GetById(long id)
        {
            return await employeeTaskRepository.GetById(id);
        }

        public async Task<Result<long>> Create(EmployeeTaskRequestDto dto)
        {
            return await employeeTaskRepository.Create(dto);
        }

        public async Task<Result<EmployeeTaskResponseDto>> Update(EmployeeTaskRequestDto dto)
        {
            return await employeeTaskRepository.Update(dto);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await employeeTaskRepository.Delete(id);
        }
    }
}
