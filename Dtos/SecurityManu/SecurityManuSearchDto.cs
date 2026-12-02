using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.SecurityManu
{
    public class SecurityManuSearchDto : PaginationDto
    {
        public string SearchTerm { get; set; } = string.Empty;
    }
}
