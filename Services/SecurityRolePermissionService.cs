using RigidProAPI.Dtos.SecurityRolePermission;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class SecurityRolePermissionService(ISecurityRolePermissionRepository securityRolePermissionRepository) : ISecurityRolePermissionService
    {
        private readonly ISecurityRolePermissionRepository securityRolePermissionRepository = securityRolePermissionRepository;

        public async Task<Result<List<SecurityRolePermissionResponseDto>>> GetAll(SecurityRolePermissionSearchDto searchDto)
        {
            return await securityRolePermissionRepository.GetAll(searchDto);
        }

        public async Task<Result<List<SecurityRolePermissionResponseDto>>> GetAll(long companyId, long roleId)
        {
            return await securityRolePermissionRepository.GetAll(companyId, roleId);
        }

        public async Task<Result<List<long>>> Create(List<SecurityRolePermissionRequestDto> dtos)
        {
            return await securityRolePermissionRepository.Create(dtos);
        }

        public async Task<Result<List<SecurityRolePermissionResponseDto>>> Update(List<SecurityRolePermissionRequestDto> dtos)
        {
            return await securityRolePermissionRepository.Update(dtos);
        }
    }
}
