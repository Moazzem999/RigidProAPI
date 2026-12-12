using RigidProAPI.Dtos.EmployeeKpi;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services.Interfaces
{
    public interface IEmployeeKpiService
    {
        Task<Result<PagedResult<EmployeeKpiResponseDto>>> GetAll(EmployeeKpiSearchDto searchDto);
        Task<Result<EmployeeKpiResponseDto>> GetByEmployeeId(long employeeId, DateTime? fromDate, DateTime? toDate);
    }
}
