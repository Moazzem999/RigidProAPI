using RigidProAPI.Entities.Common;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace RigidProAPI.Entities.Context
{
    public abstract class BaseDbContext(DbContextOptions options, ICurrentUserService currentUserService) : DbContext(options)
    {
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = currentUserService.UserId;

            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedOn = DateTime.Now;
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.Status = Status.Active;

                    entry.Entity.UpdatedOn = DateTime.Now;
                    entry.Entity.UpdatedBy = userId;

                    if (entry.Entity is UserEntity userEntity)
                    {
                        if (!userEntity.IsSuperAdmin && (!userEntity.CompanyId.HasValue || userEntity.CompanyId.Value <= 0))
                        {
                            if (currentUserService.CompanyId is > 0)
                            {
                                userEntity.CompanyId = currentUserService.CompanyId.Value;
                            }
                            else
                            {
                                throw new InvalidOperationException("CompanyId is required when creating a non-SuperAdmin user.");
                            }
                        }
                    }
                    else if (entry.Entity is ITenantEntity tenantEntity && tenantEntity.CompanyId <= 0)
                    {
                        if (currentUserService.CompanyId is > 0)
                        {
                            tenantEntity.CompanyId = currentUserService.CompanyId.Value;
                        }
                        else
                        {
                            throw new InvalidOperationException($"CompanyId is required when creating {entry.Entity.GetType().Name}.");
                        }
                    }
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedOn = DateTime.Now;
                    entry.Entity.UpdatedBy = userId;

                    // Prevent overwriting Created fields
                    entry.Property(x => x.CreatedOn).IsModified = false;
                    entry.Property(x => x.CreatedBy).IsModified = false;

                    if (entry.Entity is ITenantEntity)
                    {
                        entry.Property(nameof(ITenantEntity.CompanyId)).IsModified = false;
                    }
                    else if (entry.Entity is UserEntity)
                    {
                        entry.Property(nameof(UserEntity.CompanyId)).IsModified = false;
                    }
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
