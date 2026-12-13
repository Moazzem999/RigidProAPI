using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RigidProAPI.Entities.Common;

namespace RigidProAPI.Entities
{
    [Table("AttendanceImportBatches")]
    public class AttendanceImportBatchEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }
        public long? MappingProfileId { get; set; }

        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int TotalRows { get; set; }
        public int InsertedLogs { get; set; }
        public int DuplicateLogsSkipped { get; set; }
        public int UnmatchedRows { get; set; }
        public int InvalidRows { get; set; }
        public string? ErrorSummaryJson { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(MappingProfileId))]
        public virtual AttendanceMappingProfileEntity? MappingProfile { get; set; }
    }
}
