using RigidProAPI.Dtos.Employee;

namespace RigidProAPI.Dtos.User
{
    public class UserInfoResponseDto
    {
        public UserDto User { get; set; } = null!;
        public EmployeeResponseDto? Employee { get; set; }
    }
}
