using RigidProAPI.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskStatus = RigidProAPI.Shared.Enum.TaskStatus;

namespace RigidProAPI.Entities
{
    [Table("EmployeeTasks")]
    public class EmployeeTaskEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }
        public long EmployeeId { get; set; }

        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
        public DateTime ScheduledOn { get; set; }
        public TaskStatus TaskStatus { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedOn { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeEntity Employee { get; set; } = null!;

        [ForeignKey(nameof(ApprovedBy))]
        public virtual UserEntity? ApprovedByUser { get; set; }
    }
}
