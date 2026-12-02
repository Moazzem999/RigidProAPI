using RigidProAPI.Dtos.SecurityManu;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories.Interfaces
{
    public interface ISecurityManuRepository
    {
        Task<Result<PagedResult<SecurityManuResponseDto>>> GetAll(SecurityManuSearchDto searchDto);
        Task<Result<List<SecurityManuResponseDto>>> GetAllParentMenus();
        Task<Result<List<SecurityManuResponseDto>>> GetAllSecurityManus();
        Task<Result<SecurityManuResponseDto>> GetById(long id);
        Task<Result<long>> Create(SecurityManuRequestDto dto);
        Task<Result<SecurityManuResponseDto>> Update(SecurityManuRequestDto dto);
        Task<Result<bool>> Delete(long id);
    }
}
