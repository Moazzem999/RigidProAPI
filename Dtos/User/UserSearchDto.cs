using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.User
{
    public class UserSearchDto : PaginationDto
    {
        public long CompanyId { get; set; }
        public string SearchTerm { get; set; } = string.Empty;
    }
}
