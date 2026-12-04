using RigidProAPI.Dtos.SecurityRolePermission;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services.Interfaces
{
    public interface ISecurityRolePermissionService
    {
        Task<Result<List<SecurityRolePermissionResponseDto>>> GetAll(SecurityRolePermissionSearchDto searchDto);
        Task<Result<List<SecurityRolePermissionResponseDto>>> GetAll(long companyId, long roleId);
        Task<Result<List<long>>> Create(List<SecurityRolePermissionRequestDto> dtos);
        Task<Result<List<SecurityRolePermissionResponseDto>>> Update(List<SecurityRolePermissionRequestDto> dtos);
    }
}
