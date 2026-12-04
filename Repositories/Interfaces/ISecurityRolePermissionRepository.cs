using RigidProAPI.Dtos.SecurityRolePermission;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories.Interfaces
{
    public interface ISecurityRolePermissionRepository
    {
        Task<Result<List<SecurityRolePermissionResponseDto>>> GetAll(SecurityRolePermissionSearchDto searchDto);
        Task<Result<List<SecurityRolePermissionResponseDto>>> GetAll(long companyId, long roleId);
        Task<Result<List<long>>> Create(List<SecurityRolePermissionRequestDto> dtos);
        Task<Result<List<SecurityRolePermissionResponseDto>>> Update(List<SecurityRolePermissionRequestDto> dtos);
    }
}
