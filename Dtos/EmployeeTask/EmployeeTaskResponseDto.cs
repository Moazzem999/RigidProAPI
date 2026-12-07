using RigidProAPI.Dtos.Common;
using TaskStatus = RigidProAPI.Shared.Enum.TaskStatus;

namespace RigidProAPI.Dtos.EmployeeTask
{
    public class EmployeeTaskResponseDto : BaseDto
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime ScheduledOn { get; set; }
        public TaskStatus TaskStatus { get; set; }
        public long? ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedOn { get; set; }
    }
}
