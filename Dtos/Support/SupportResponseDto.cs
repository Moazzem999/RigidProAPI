using RigidProAPI.Dtos.Common;
using RigidProAPI.Shared.Enum;

namespace RigidProAPI.Dtos.Support
{
    public class SupportResponseDto : BaseDto
    {
        public long CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public long UserId { get; set; }
        public string? UserName { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public SupportTicketStatus TicketStatus { get; set; }
        public string? AdminRemarks { get; set; }
        public DateTime? ResolvedOn { get; set; }
    }
}
