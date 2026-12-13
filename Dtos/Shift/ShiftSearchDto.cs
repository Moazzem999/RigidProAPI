using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.Shift
{
    public class ShiftSearchDto : PaginationDto
    {
        public string? SearchTerm { get; set; }
    }
}
