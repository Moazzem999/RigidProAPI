using RigidProAPI.Dtos.Common;
using RigidProAPI.Shared.Enum;

namespace RigidProAPI.Dtos.Support
{
    public class SupportSearchDto : PaginationDto
    {
        public string SearchTerm { get; set; } = string.Empty;
        public SupportTicketStatus? TicketStatus { get; set; }
        public long? CompanyId { get; set; }
    }
}
