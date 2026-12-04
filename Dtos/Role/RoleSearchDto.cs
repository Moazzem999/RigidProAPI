using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.Role
{
    public class RoleSearchDto : PaginationDto
    {
        public long CompanyId { get; set; }
        public string SearchTerm { get; set; } = string.Empty;
    }
}
