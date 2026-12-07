using System.ComponentModel.DataAnnotations.Schema;
using RigidProAPI.Entities.Common;

namespace RigidProAPI.Entities
{
    [Table("SecurityRolePermissions")]
    public class SecurityRolePermissionEntity : BaseEntity, ITenantEntity
    {
        public long CompanyId { get; set; }
        public long RoleId { get; set; }
        public long SecurityManuId { get; set; }

        public bool IsView { get; set; }
        public bool IsInsert { get; set; }
        public bool IsModify { get; set; }
        public bool IsDelete { get; set; }
        public bool IsReport { get; set; }
        public bool IsApproval { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CompanyId))]
        public virtual CompanyEntity? Company { get; set; }

        [ForeignKey(nameof(RoleId))]
        public virtual RoleEntity Role { get; set; } = null!;

        [ForeignKey(nameof(SecurityManuId))]
        public virtual SecurityManuEntity SecurityManu { get; set; } = null!;
    }
}
