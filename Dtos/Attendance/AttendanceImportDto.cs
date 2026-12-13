namespace RigidProAPI.Dtos.Attendance
{
    public class AttendanceImportPreviewRequestDto
    {
        public IFormFile File { get; set; } = null!;
        public int HeaderRowIndex { get; set; } = 1;
        public string? SheetName { get; set; }
    }

    public class AttendanceImportPreviewResponseDto
    {
        public List<string> Sheets { get; set; } = [];
        public List<string> Headers { get; set; } = [];
        public List<Dictionary<string, string?>> SampleRows { get; set; } = [];
    }

    public class AttendanceImportRequestDto
    {
        public IFormFile File { get; set; } = null!;
        public long? MappingProfileId { get; set; }
        public string? SheetName { get; set; }
        public string? EmployeeCodeColumn { get; set; }
        public string? PunchDateTimeColumn { get; set; }
        public string? PunchDateColumn { get; set; }
        public string? PunchTimeColumn { get; set; }
        public string? DateTimeFormat { get; set; }
        public int HeaderRowIndex { get; set; } = 1;
    }

    public class UnmatchedEmployeeReportDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public int PunchCount { get; set; }
        public List<int> RowNumbers { get; set; } = [];
    }

    public class AttendanceImportResultDto
    {
        public long BatchId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int TotalRows { get; set; }
        public int InsertedLogs { get; set; }
        public int DuplicateLogsSkipped { get; set; }
        public int UnmatchedRows { get; set; }
        public int InvalidRows { get; set; }
        public List<UnmatchedEmployeeReportDto> UnmatchedEmployees { get; set; } = [];
    }
}
