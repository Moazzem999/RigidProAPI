namespace RigidProAPI.Dtos.UserRoleMapping
{
    public class UserRoleMappingRequestDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long RoleId { get; set; }
        public long? CompanyId { get; set; }
    }
}
