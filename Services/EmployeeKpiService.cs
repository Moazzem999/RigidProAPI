using RigidProAPI.Dtos.EmployeeKpi;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class EmployeeKpiService(IEmployeeKpiRepository employeeKpiRepository) : IEmployeeKpiService
    {
        private readonly IEmployeeKpiRepository employeeKpiRepository = employeeKpiRepository;

        public async Task<Result<PagedResult<EmployeeKpiResponseDto>>> GetAll(EmployeeKpiSearchDto searchDto)
        {
            return await employeeKpiRepository.GetAll(searchDto);
        }

        public async Task<Result<EmployeeKpiResponseDto>> GetByEmployeeId(
            long employeeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            return await employeeKpiRepository.GetByEmployeeId(employeeId, fromDate, toDate);
        }
    }
}
