namespace RigidProAPI.Dtos.EmployeeKpi
{
    public class EmployeeKpiResponseDto
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string? ImagePath { get; set; }

        public int TotalTasks { get; set; }
        public int PendingApprovalCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int CompletedCount { get; set; }

        public decimal CompletionRate { get; set; }
        public decimal ApprovalRate { get; set; }
        public decimal RejectionRate { get; set; }
        public decimal PendingApprovalRate { get; set; }
    }
}
