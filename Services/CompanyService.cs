using RigidProAPI.Dtos.Common;
using RigidProAPI.Dtos.Company;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class CompanyService(ICompanyRepository companyRepository) : ICompanyService
    {
        private readonly ICompanyRepository companyRepository = companyRepository;

        public async Task<Result<PagedResult<CompanyResponseDto>>> GetAll(CompanySearchDto searchDto)
        {
            return await companyRepository.GetAll(searchDto);
        }

        public async Task<Result<List<CompanyResponseDto>>> GetAllCompanies()
        {
            return await companyRepository.GetAllCompanies();
        }

        public async Task<Result<CompanyResponseDto>> GetById(long id)
        {
            return await companyRepository.GetById(id);
        }

        public async Task<Result<long>> Create(CompanyRequestDto dto)
        {
            return await companyRepository.Create(dto);
        }

        public async Task<Result<CompanyResponseDto>> Update(CompanyRequestDto dto)
        {
            return await companyRepository.Update(dto);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await companyRepository.Delete(id);
        }
    }
}
