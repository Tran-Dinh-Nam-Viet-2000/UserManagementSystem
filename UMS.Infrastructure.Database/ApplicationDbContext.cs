using Microsoft.EntityFrameworkCore;
using UMS.Admins.Domain.Entites;
using UMS.Admins.Domain.Entities;
using UMS.Auth.Domain.Entities;
using UMS.Roles.Domain.Entities;
using UMS.Users.Domain.Entities;
namespace UMS.Infrastructure.Database
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        // Create the DbSet with Entity
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<AdminRole> AdminRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<EmailConfirmation> EmailConfirmation { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AdminRole>()
                .HasKey(ar => new { ar.AdminId, ar.RoleId });

            modelBuilder.Entity<RolePermission>()
                .HasKey(ar => new {ar.RoleId, ar.PermissionId});

            modelBuilder.Entity<UserRole>()
                .HasKey(ar => new {ar.UserId, ar.RoleId});
        }
    }
}
