using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.SecurityManu
{
    public class SecurityManuResponseDto : BaseDto
    {
        public long? ParentManuId { get; set; }
        public string? ParentManuName { get; set; }
        public string ManuName { get; set; } = string.Empty;
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? Remarks { get; set; }
        public string? Icon { get; set; }
        public int? Sort { get; set; }
    }
}
