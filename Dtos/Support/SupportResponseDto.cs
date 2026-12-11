using RigidProAPI.Dtos.Common;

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
        public string TicketStatus { get; set; } = string.Empty;
        public string? AdminRemarks { get; set; }
        public DateTime? ResolvedOn { get; set; }
    }
}
