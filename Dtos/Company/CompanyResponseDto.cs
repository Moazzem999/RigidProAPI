using RigidProAPI.Dtos.Common;

namespace RigidProAPI.Dtos.Company
{
    public class CompanyResponseDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public string? CompanyCode { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? LogoPath { get; set; }
    }
}
