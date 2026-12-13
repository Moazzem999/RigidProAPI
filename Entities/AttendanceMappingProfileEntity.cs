using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RigidProAPI.Entities.Common;

namespace RigidProAPI.Entities
{
    [Table("AttendanceMappingProfiles")]
    public class AttendanceMappingProfileEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }

        [MaxLength(100)]
        public string ProfileName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string EmployeeCodeColumn { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? PunchDateTimeColumn { get; set; }

        [MaxLength(100)]
        public string? PunchDateColumn { get; set; }

        [MaxLength(100)]
        public string? PunchTimeColumn { get; set; }

        [MaxLength(50)]
        public string? DateTimeFormat { get; set; }

        public int HeaderRowIndex { get; set; } = 1;

        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }
    }
}
