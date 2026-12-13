using RigidProAPI.Dtos.Common;
using RigidProAPI.Shared.Enum;

namespace RigidProAPI.Dtos.Attendance
{
    public class DailyAttendanceSearchDto : PaginationDto
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public long? EmployeeId { get; set; }
        public AttendanceStatus? AttendanceStatus { get; set; }
        public string? Search { get; set; }
    }

    public class DailyAttendanceResponseDto
    {
        public long Id { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public long? ShiftId { get; set; }
        public string? ShiftName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? CheckInDateTime { get; set; }
        public DateTime? CheckOutDateTime { get; set; }
        public int TotalPunches { get; set; }
        public decimal? WorkingHours { get; set; }
        public int LateMinutes { get; set; }
        public int EarlyOutMinutes { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        public string AttendanceStatusName { get; set; } = string.Empty;
        public bool IsManualOverride { get; set; }
        public string? Remarks { get; set; }
    }

    public class DailyAttendanceOverrideDto
    {
        public long? EmployeeId { get; set; }
        public DateTime? AttendanceDate { get; set; }
        public DateTime? CheckInDateTime { get; set; }
        public DateTime? CheckOutDateTime { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        public string? Remarks { get; set; }
    }

    public class AttendanceLogSearchDto : PaginationDto
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public long? EmployeeId { get; set; }
        public long? ImportBatchId { get; set; }
    }

    public class AttendanceLogResponseDto
    {
        public long Id { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime PunchDateTime { get; set; }
        public DateTime LogicalAttendanceDate { get; set; }
        public long ImportBatchId { get; set; }
    }

    public class AttendanceImportBatchResponseDto
    {
        public long Id { get; set; }
        public long? MappingProfileId { get; set; }
        public string? MappingProfileName { get; set; }
        public string FileName { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int TotalRows { get; set; }
        public int InsertedLogs { get; set; }
        public int DuplicateLogsSkipped { get; set; }
        public int UnmatchedRows { get; set; }
        public int InvalidRows { get; set; }
        public string? ErrorSummaryJson { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
