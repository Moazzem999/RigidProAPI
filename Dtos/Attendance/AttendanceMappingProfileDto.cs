using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.Attendance
{
    public class AttendanceMappingProfileRequestDto
    {
        public long Id { get; set; }
        public string ProfileName { get; set; } = string.Empty;
        public string EmployeeCodeColumn { get; set; } = string.Empty;
        public string? PunchDateTimeColumn { get; set; }
        public string? PunchDateColumn { get; set; }
        public string? PunchTimeColumn { get; set; }
        public string? DateTimeFormat { get; set; }
        public int HeaderRowIndex { get; set; } = 1;
    }

    public class AttendanceMappingProfileResponseDto : BaseDto
    {
        public string ProfileName { get; set; } = string.Empty;
        public string EmployeeCodeColumn { get; set; } = string.Empty;
        public string? PunchDateTimeColumn { get; set; }
        public string? PunchDateColumn { get; set; }
        public string? PunchTimeColumn { get; set; }
        public string? DateTimeFormat { get; set; }
        public int HeaderRowIndex { get; set; }
    }
}
