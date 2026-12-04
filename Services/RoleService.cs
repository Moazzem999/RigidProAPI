using RigidProAPI.Dtos.Role;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class RoleService(IRoleRepository roleRepository) : IRoleService
    {
        private readonly IRoleRepository roleRepository = roleRepository;

        public async Task<Result<PagedResult<RoleResponseDto>>> GetAll(RoleSearchDto searchDto)
        {
            return await roleRepository.GetAll(searchDto);
        }

        public async Task<Result<List<RoleResponseDto>>> GetAllRoles(long companyId)
        {
            return await roleRepository.GetAllRoles(companyId);
        }

        public async Task<Result<RoleResponseDto>> GetById(long id)
        {
            return await roleRepository.GetById(id);
        }

        public async Task<Result<long>> Create(RoleRequestDto dto)
        {
            return await roleRepository.Create(dto);
        }

        public async Task<Result<RoleResponseDto>> Update(RoleRequestDto dto)
        {
            return await roleRepository.Update(dto);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await roleRepository.Delete(id);
        }
    }
}
