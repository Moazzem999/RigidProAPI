using System.ComponentModel;

namespace RigidProAPI.Shared.Enum
{
    public enum AttendanceStatus
    {
        [Description("Present")]
        Present = 1,
        [Description("Late")]
        Late = 2,
        [Description("Half Day")]
        HalfDay = 3,
        [Description("Incomplete")]
        Incomplete = 4,
        [Description("Absent")]
        Absent = 5
    }
}
