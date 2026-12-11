using RigidProAPI.Shared.Enum;

namespace RigidProAPI.Dtos.Support
{
    public class SupportRequestDto
    {
        public long Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IFormFile? Image { get; set; }
        public SupportTicketStatus? TicketStatus { get; set; }
        public string? AdminRemarks { get; set; }
    }
}
