using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.EmployeeTask
{
    public class EmployeeTaskSearchDto : PaginationDto
    {
        public string SearchTerm { get; set; } = string.Empty;
    }
}
