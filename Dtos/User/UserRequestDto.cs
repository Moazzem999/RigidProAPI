namespace RigidProAPI.Dtos.User
{
    public class UserRequestDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public long? EmployeeId { get; set; }
        public long? CompanyId { get; set; }
    }
}
