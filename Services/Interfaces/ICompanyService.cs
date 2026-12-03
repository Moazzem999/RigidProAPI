using RigidProAPI.Dtos.Common;
using RigidProAPI.Dtos.Company;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services.Interfaces
{
    public interface ICompanyService
    {
        Task<Result<PagedResult<CompanyResponseDto>>> GetAll(CompanySearchDto searchDto);
        Task<Result<List<CompanyResponseDto>>> GetAllCompanies();
        Task<Result<CompanyResponseDto>> GetById(long id);
        Task<Result<long>> Create(CompanyRequestDto dto);
        Task<Result<CompanyResponseDto>> Update(CompanyRequestDto dto);
        Task<Result<bool>> Delete(long id);
    }
}
