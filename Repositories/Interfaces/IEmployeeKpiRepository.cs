using RigidProAPI.Dtos.EmployeeKpi;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories.Interfaces
{
    public interface IEmployeeKpiRepository
    {
        Task<Result<PagedResult<EmployeeKpiResponseDto>>> GetAll(EmployeeKpiSearchDto searchDto);
        Task<Result<EmployeeKpiResponseDto>> GetByEmployeeId(long employeeId, DateTime? fromDate, DateTime? toDate);
    }
}
