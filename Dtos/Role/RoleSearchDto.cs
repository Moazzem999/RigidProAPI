using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.Role
{
    public class RoleSearchDto : PaginationDto
    {
        public string SearchTerm { get; set; } = string.Empty;
    }
}
