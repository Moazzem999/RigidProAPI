using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RigidProAPI.Entities.Common;
using RigidProAPI.Shared.Enum;

namespace RigidProAPI.Entities
{
    [Table("DailyAttendances")]
    [Index(nameof(CompanyId), nameof(EmployeeId), nameof(AttendanceDate), IsUnique = true)]
    public class DailyAttendanceEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }
        public long EmployeeId { get; set; }
        public long? ShiftId { get; set; }

        [Column(TypeName = "date")]
        public DateTime AttendanceDate { get; set; }

        public DateTime? CheckInDateTime { get; set; }
        public DateTime? CheckOutDateTime { get; set; }
        public int TotalPunches { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? WorkingHours { get; set; }

        public int LateMinutes { get; set; }
        public int EarlyOutMinutes { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        public bool IsManualOverride { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeEntity? Employee { get; set; }

        [ForeignKey(nameof(ShiftId))]
        public virtual ShiftEntity? Shift { get; set; }
    }
}
