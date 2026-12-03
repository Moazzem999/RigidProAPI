using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.Company
{
    public class CompanySearchDto : PaginationDto
    {
        public string SearchTerm { get; set; } = string.Empty;
    }
}
