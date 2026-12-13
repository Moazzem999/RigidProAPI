using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RigidProAPI.Entities.Common;

namespace RigidProAPI.Entities
{
    [Table("Shifts")]
    public class ShiftEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsNightShift { get; set; }
        public int GraceMinutes { get; set; }
        public int? HalfDayThresholdMinutes { get; set; }
        public TimeSpan? DayCutoffTime { get; set; }
        public bool IsDefault { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        public ICollection<EmployeeEntity> Employees { get; set; } = new List<EmployeeEntity>();
    }
}
