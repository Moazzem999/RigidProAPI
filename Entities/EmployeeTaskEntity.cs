using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RigidProAPI.Entities.Common;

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

        // Navigation Properties
        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeEntity Employee { get; set; } = null!;
    }
}
