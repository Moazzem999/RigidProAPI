namespace RigidProAPI.Dtos.Company
{
    public class CompanyRequestDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? CompanyCode { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public IFormFile? Logo { get; set; }

        // Optional initial Company Admin account for onboarding
        public string? AdminName { get; set; }
        public string? AdminEmail { get; set; }
        public string? AdminUserName { get; set; }
        public string? AdminPassword { get; set; }
    }
}
