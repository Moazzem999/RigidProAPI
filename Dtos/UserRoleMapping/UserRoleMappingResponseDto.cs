using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.UserRoleMapping
{
    public class UserRoleMappingResponseDto : BaseDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public long RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }
}
