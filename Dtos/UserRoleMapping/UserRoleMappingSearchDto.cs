using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.UserRoleMapping
{
    public class UserRoleMappingSearchDto : PaginationDto
    {
        public long CompanyId { get; set; }
        public string SearchTerm { get; set; } = string.Empty;
    }
}
