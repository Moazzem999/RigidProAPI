using RigidProAPI.Dtos.UserRoleMapping;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class UserRoleMappingService(IUserRoleMappingRepository userRoleMappingRepository) : IUserRoleMappingService
    {
        private readonly IUserRoleMappingRepository userRoleMappingRepository = userRoleMappingRepository;

        public async Task<Result<PagedResult<UserRoleMappingResponseDto>>> GetAll(UserRoleMappingSearchDto searchDto)
        {
            return await userRoleMappingRepository.GetAll(searchDto);
        }

        public async Task<Result<UserRoleMappingResponseDto>> GetById(long id)
        {
            return await userRoleMappingRepository.GetById(id);
        }

        public async Task<Result<long>> Create(UserRoleMappingRequestDto dto)
        {
            return await userRoleMappingRepository.Create(dto);
        }

        public async Task<Result<UserRoleMappingResponseDto>> Update(UserRoleMappingRequestDto dto)
        {
            return await userRoleMappingRepository.Update(dto);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await userRoleMappingRepository.Delete(id);
        }
    }
}
