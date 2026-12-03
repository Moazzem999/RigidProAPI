using System.ComponentModel.DataAnnotations.Schema;
using RigidProAPI.Entities.Common;

namespace RigidProAPI.Entities
{
    [Table("UserRoleMappings")]
    public class UserRoleMappingEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }
        public long UserId { get; set; }
        public long RoleId { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual UserEntity User { get; set; } = null!;

        [ForeignKey(nameof(RoleId))]
        public virtual RoleEntity Role { get; set; } = null!;
    }
}
