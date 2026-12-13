using RigidProAPI.Dtos.Shift;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories.Interfaces
{
    public interface IShiftRepository
    {
        Task<Result<PagedResult<ShiftResponseDto>>> GetAll(ShiftSearchDto searchDto);
        Task<Result<List<ShiftResponseDto>>> GetAllActive();
        Task<Result<ShiftResponseDto>> GetById(long id);
        Task<Result<long>> Create(ShiftRequestDto dto);
        Task<Result<ShiftResponseDto>> Update(ShiftRequestDto dto);
        Task<Result<bool>> Delete(long id);
    }
}
