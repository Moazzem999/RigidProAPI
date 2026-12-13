using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RigidProAPI.Entities.Common;
using RigidProAPI.Shared.Enum;

namespace RigidProAPI.Entities
{
    [Table("Employees")]
    public class EmployeeEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }

        [MaxLength(50)]
        public string EmployeeCode { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(150)]
        public string FatherName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string NidNo { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Mobile { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public Religion Religion { get; set; }

        [MaxLength(100)]
        public string Designation { get; set; } = string.Empty;

        [MaxLength(50)]
        public string AcademicQualification { get; set; } = string.Empty;

        [MaxLength(500)]
        public string PresentAddress { get; set; } = string.Empty;

        [MaxLength(500)]
        public string PermanentAddress { get; set; } = string.Empty;

        public DateTime? JoiningDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        [MaxLength(255)]
        public string? ImagePath { get; set; }

        [MaxLength(255)]
        public string? NidImagePath { get; set; }

        public long? ShiftId { get; set; }

        // Navigation Property
        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(ShiftId))]
        public virtual ShiftEntity? Shift { get; set; }

        public virtual UserEntity? User { get; set; }
        public ICollection<EmployeeTaskEntity> EmployeeTasks { get; set; } = new List<EmployeeTaskEntity>();
    }
}
