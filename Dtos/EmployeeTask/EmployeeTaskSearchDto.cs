using RigidProAPI.Dtos.Common;
using TaskStatus = RigidProAPI.Shared.Enum.TaskStatus;

namespace RigidProAPI.Dtos.EmployeeTask
{
    public class EmployeeTaskSearchDto : PaginationDto
    {
        public string SearchTerm { get; set; } = string.Empty;
        public TaskStatus? TaskStatus { get; set; }
    }
}
