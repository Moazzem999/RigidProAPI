using RigidProAPI.Dtos.Shift;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class ShiftService(IShiftRepository shiftRepository) : IShiftService
    {
        private readonly IShiftRepository shiftRepository = shiftRepository;

        public Task<Result<PagedResult<ShiftResponseDto>>> GetAll(ShiftSearchDto searchDto)
            => shiftRepository.GetAll(searchDto);

        public Task<Result<List<ShiftResponseDto>>> GetAllActive()
            => shiftRepository.GetAllActive();

        public Task<Result<ShiftResponseDto>> GetById(long id)
            => shiftRepository.GetById(id);

        public Task<Result<long>> Create(ShiftRequestDto dto)
            => shiftRepository.Create(dto);

        public Task<Result<ShiftResponseDto>> Update(ShiftRequestDto dto)
            => shiftRepository.Update(dto);

        public Task<Result<bool>> Delete(long id)
            => shiftRepository.Delete(id);
    }
}
