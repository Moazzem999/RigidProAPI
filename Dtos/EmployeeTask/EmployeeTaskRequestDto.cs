using TaskStatus = RigidProAPI.Shared.Enum.TaskStatus;

namespace RigidProAPI.Dtos.EmployeeTask
{
    public class EmployeeTaskRequestDto
    {
        public long Id { get; set; }
        public long? EmployeeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime ScheduledOn { get; set; }
        public TaskStatus? TaskStatus { get; set; }
    }
}
