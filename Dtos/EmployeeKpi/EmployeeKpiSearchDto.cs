using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.EmployeeKpi
{
    public class EmployeeKpiSearchDto : PaginationDto
    {
        public string SearchTerm { get; set; } = string.Empty;
        public long? EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
