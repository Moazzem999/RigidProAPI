using System.ComponentModel;

namespace RigidProAPI.Shared.Enum
{
    public enum SupportTicketStatus
    {
        [Description("Open")]
        Open = 1,
        [Description("In Progress")]
        InProgress = 2,
        [Description("Resolved")]
        Resolved = 3,
        [Description("Closed")]
        Closed = 4
    }
}
