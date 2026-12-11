using RigidProAPI.Dtos.User;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Repositories.Interfaces
{
    public interface IUsersRepository
    {
        Task<Result<PagedResult<UserDto>>> GetAllUsers(UserSearchDto searchDto);
        Task<Result<List<UserDto>>> GetAllUsers(long companyId);
        Task<Result<long>> Create(UserRequestDto dto);
        Task<Result<UserDto>> Update(UserRequestDto dto);
        Task<Result<bool>> Delete(long id);
        Task<Result<LoginResponseDto>> Login(LoginRequestDto dto);
        Task<Result<bool>> ChangePassword(ChangePasswordRequestDto dto);
        Task<Result<string?>> UpdateProfilePhoto(UpdateProfilePhotoRequestDto dto);
        Task<Result<UserInfoResponseDto>> GetUserInfo();
    }
}
