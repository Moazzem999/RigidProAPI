using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RigidProAPI.Entities.Common;

namespace RigidProAPI.Entities
{
    [Table("AttendanceLogs")]
    [Index(nameof(CompanyId), nameof(EmployeeId), nameof(PunchDateTime), IsUnique = true)]
    [Index(nameof(CompanyId), nameof(EmployeeId), nameof(LogicalAttendanceDate))]
    public class AttendanceLogEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }
        public long EmployeeId { get; set; }

        [MaxLength(50)]
        public string EmployeeCode { get; set; } = string.Empty;

        public DateTime PunchDateTime { get; set; }

        [Column(TypeName = "date")]
        public DateTime LogicalAttendanceDate { get; set; }

        public long ImportBatchId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeEntity? Employee { get; set; }

        [ForeignKey(nameof(ImportBatchId))]
        public virtual AttendanceImportBatchEntity? ImportBatch { get; set; }
    }
}
