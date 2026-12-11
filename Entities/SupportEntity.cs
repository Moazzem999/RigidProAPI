using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RigidProAPI.Entities.Common;
using RigidProAPI.Shared.Enum;

namespace RigidProAPI.Entities
{
    [Table("Supports")]
    public class SupportEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }
        public long UserId { get; set; }

        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? ImagePath { get; set; }

        public SupportTicketStatus TicketStatus { get; set; } = SupportTicketStatus.Open;

        [MaxLength(1000)]
        public string? AdminRemarks { get; set; }

        public DateTime? ResolvedOn { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual UserEntity? User { get; set; }
    }
}
