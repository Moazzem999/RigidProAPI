namespace RigidProAPI.Dtos.User
{
    public class UserLoginResponseDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public long? RoleId { get; set; }
        public string? RoleName { get; set; }
        public long? EmployeeId { get; set; }
        public long? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public bool IsSuperAdmin { get; set; }
        public string? ImagePath { get; set; }
    }
}
