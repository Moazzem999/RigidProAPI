using RigidProAPI.Dtos.Support;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class SupportService(ISupportRepository supportRepository) : ISupportService
    {
        private readonly ISupportRepository supportRepository = supportRepository;

        public async Task<Result<PagedResult<SupportResponseDto>>> GetAllForAdmin(SupportSearchDto searchDto)
        {
            return await supportRepository.GetAllForAdmin(searchDto);
        }

        public async Task<Result<PagedResult<SupportResponseDto>>> GetAllForUser(SupportSearchDto searchDto)
        {
            return await supportRepository.GetAllForUser(searchDto);
        }

        public async Task<Result<SupportResponseDto>> GetById(long id)
        {
            return await supportRepository.GetById(id);
        }

        public async Task<Result<long>> Create(SupportRequestDto dto)
        {
            return await supportRepository.Create(dto);
        }

        public async Task<Result<SupportResponseDto>> Update(SupportRequestDto dto)
        {
            return await supportRepository.Update(dto);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await supportRepository.Delete(id);
        }
    }
}
