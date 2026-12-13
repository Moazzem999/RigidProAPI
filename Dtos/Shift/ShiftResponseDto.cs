using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.Shift
{
    public class ShiftResponseDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsNightShift { get; set; }
        public int GraceMinutes { get; set; }
        public int? HalfDayThresholdMinutes { get; set; }
        public TimeSpan? DayCutoffTime { get; set; }
        public bool IsDefault { get; set; }
    }
}
