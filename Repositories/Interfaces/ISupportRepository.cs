using RigidProAPI.Dtos.Support;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories.Interfaces
{
    public interface ISupportRepository
    {
        Task<Result<PagedResult<SupportResponseDto>>> GetAllForAdmin(SupportSearchDto searchDto);
        Task<Result<PagedResult<SupportResponseDto>>> GetAllForUser(SupportSearchDto searchDto);
        Task<Result<SupportResponseDto>> GetById(long id);
        Task<Result<long>> Create(SupportRequestDto dto);
        Task<Result<SupportResponseDto>> Update(SupportRequestDto dto);
        Task<Result<bool>> Delete(long id);
    }
}
