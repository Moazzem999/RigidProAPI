using RigidProAPI.Dtos.User;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class UsersService(IUsersRepository usersRepository) : IUsersService
    {
        public async Task<Result<PagedResult<UserDto>>> GetAllUsers(UserSearchDto searchDto)
        {
            return await usersRepository.GetAllUsers(searchDto);
        }

        public async Task<Result<List<UserDto>>> GetAllUsers(long companyId)
        {
            return await usersRepository.GetAllUsers(companyId);
        }

        public async Task<Result<long>> Create(UserRequestDto dto)
        {
            return await usersRepository.Create(dto);
        }

        public async Task<Result<UserDto>> Update(UserRequestDto dto)
        {
            return await usersRepository.Update(dto);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await usersRepository.Delete(id);
        }

        public async Task<Result<LoginResponseDto>> Login(LoginRequestDto dto)
        {
            return await usersRepository.Login(dto);
        }

        public async Task<Result<bool>> ChangePassword(ChangePasswordRequestDto dto)
        {
            return await usersRepository.ChangePassword(dto);
        }

        public async Task<Result<string?>> UpdateProfilePhoto(UpdateProfilePhotoRequestDto dto)
        {
            return await usersRepository.UpdateProfilePhoto(dto);
        }

        public async Task<Result<UserInfoResponseDto>> GetUserInfo()
        {
            return await usersRepository.GetUserInfo();
        }
    }
}
