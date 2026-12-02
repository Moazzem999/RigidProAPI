using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.UserRoleMapping
{
    public class UserRoleMappingSearchDto : PaginationDto
    {
        public string SearchTerm { get; set; } = string.Empty;
    }
}
