namespace RigidProAPI.Dtos.Shift
{
    public class ShiftRequestDto
    {
        public long Id { get; set; }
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
