using System.ComponentModel;

namespace RigidProAPI.Shared.Enum
{
    public enum TaskStatus
    {
        [Description("Pending Approval")]
        PendingApproval = 1,
        [Description("Approved")]
        Approved = 2,
        [Description("Rejected")]
        Rejected = 3,
        [Description("Completed ")]
        Completed = 4
    }
}
