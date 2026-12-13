using RigidProAPI.Dtos.Common;
using RigidProAPI.Shared.Enum;

namespace RigidProAPI.Dtos.Employee
{
    public class EmployeeResponseDto : BaseDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public string NidNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public Religion Religion { get; set; }
        public string Designation { get; set; } = string.Empty;
        public string AcademicQualification { get; set; } = string.Empty;
        public string PresentAddress { get; set; } = string.Empty;
        public string PermanentAddress { get; set; } = string.Empty;
        public DateTime? JoiningDate { get; set; }
        public decimal Salary { get; set; }
        public string? ImagePath { get; set; }
        public string? NidImagePath { get; set; }
        public long? ShiftId { get; set; }
        public bool IsUser { get; set; }
    }
}
