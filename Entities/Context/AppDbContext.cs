using RigidProAPI.Entities.Common;
using RigidProAPI.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace RigidProAPI.Entities.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options,
    ICurrentUserService currentUserService) : BaseDbContext(options, currentUserService)
    {
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public DbSet<CompanyEntity> Companies { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<UserRoleMappingEntity> UserRoleMappings { get; set; }
        public DbSet<SecurityManuEntity> SecurityManus { get; set; }
        public DbSet<SecurityRolePermissionEntity> SecurityRolePermissions { get; set; }
        public DbSet<EmployeeEntity> Employees { get; set; }
        public DbSet<EmployeeTaskEntity> EmployeeTasks { get; set; }
        public DbSet<LocationHistoryEntity> LocationHistories { get; set; }
        public DbSet<SupportEntity> Supports { get; set; }
        public DbSet<ShiftEntity> Shifts { get; set; }
        public DbSet<AttendanceMappingProfileEntity> AttendanceMappingProfiles { get; set; }
        public DbSet<AttendanceImportBatchEntity> AttendanceImportBatches { get; set; }
        public DbSet<AttendanceLogEntity> AttendanceLogs { get; set; }
        public DbSet<DailyAttendanceEntity> DailyAttendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureTenantFilter<EmployeeEntity>(modelBuilder);
            ConfigureTenantFilter<EmployeeTaskEntity>(modelBuilder);
            ConfigureTenantFilter<LocationHistoryEntity>(modelBuilder);
            ConfigureTenantFilter<RoleEntity>(modelBuilder);
            ConfigureTenantFilter<UserRoleMappingEntity>(modelBuilder);
            ConfigureTenantFilter<SecurityRolePermissionEntity>(modelBuilder);
            ConfigureTenantFilter<SupportEntity>(modelBuilder);
            ConfigureTenantFilter<ShiftEntity>(modelBuilder);
            ConfigureTenantFilter<AttendanceMappingProfileEntity>(modelBuilder);
            ConfigureTenantFilter<AttendanceImportBatchEntity>(modelBuilder);
            ConfigureTenantFilter<AttendanceLogEntity>(modelBuilder);
            ConfigureTenantFilter<DailyAttendanceEntity>(modelBuilder);

            modelBuilder.Entity<UserEntity>().HasQueryFilter(u =>
                _currentUserService.IsSuperAdmin ||
                (_currentUserService.CompanyId != null && u.CompanyId == _currentUserService.CompanyId));

            foreach (var fk in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => fk.PrincipalEntityType.ClrType == typeof(CompanyEntity)))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        private void ConfigureTenantFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : class, ITenantEntity
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
                _currentUserService.IsSuperAdmin ||
                (_currentUserService.CompanyId != null && e.CompanyId == _currentUserService.CompanyId));
        }
    }
}
