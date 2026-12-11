using RigidProAPI.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RigidProAPI.Entities
{
    [Table("Users")]
    public class UserEntity : BaseEntity
    {
        public long? CompanyId { get; set; }
        public bool IsSuperAdmin { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public long? EmployeeId { get; set; }

        [MaxLength(255)]
        public string? ImagePath { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeEntity? Employee { get; set; }

        // Navigation Properties
        public ICollection<UserRoleMappingEntity> UserRoleMappings { get; set; } = new List<UserRoleMappingEntity>();
    }
}
