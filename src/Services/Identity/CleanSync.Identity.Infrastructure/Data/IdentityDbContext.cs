using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CleanSync.Identity.Domain.Entities;

namespace CleanSync.Identity.Infrastructure.Data
{
    public class IdentityDbContext : IdentityDbContext<User, Role, Guid>
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
            : base(options) { }

        // DbSets for domain-specific entities
        public DbSet<Admin> Admins { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<BackupCode> BackupCodes { get; set; }
        public DbSet<Customer> Customers { get; set; } = default!;
        public DbSet<MFASettings> MFASettings { get; set; }
        public DbSet<PasswordHistory> PasswordHistories { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<TrustedDevice> TrustedDevices { get; set; }
        public DbSet<Worker> Workers { get; set; } = default!;
        public DbSet<UserRole> UserRoles { get; set; }
        

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Session>().HasKey(s => s.Id);
            builder.Entity<RefreshToken>().HasKey(rt => rt.Id);
            builder.Entity<TrustedDevice>().HasKey(td => td.Id);
            builder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });
            builder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });


            builder.Entity<Customer>()
     .HasOne(c => c.User)
     .WithOne(u => u.CustomerProfile)
     .HasForeignKey<Customer>(c => c.UserId)
     .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Worker>()
                .HasOne(w => w.User)
                .WithOne(u => u.WorkerProfile)
                .HasForeignKey<Worker>(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // RefreshToken → Session (Many-to-One)
            builder.Entity<RefreshToken>()
                   .HasOne(rt => rt.Session)
                   .WithMany(s => s.RefreshTokens)
                   .HasForeignKey(rt => rt.SessionId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict); // 💡 Prevents cascade cycle

            // Session → TrustedDevice
            builder.Entity<Session>()
                   .HasOne(s => s.TrustedDevice)
                   .WithMany(td => td.Sessions)
                   .HasForeignKey(s => s.TrustedDeviceId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            // Session → Customer
            builder.Entity<Session>()
                   .HasOne(s => s.Customer)
                   .WithMany(c => c.Sessions)
                   .HasForeignKey(s => s.CustomerId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            // Session → Worker
            builder.Entity<Session>()
                   .HasOne(s => s.Worker)
                   .WithMany(w => w.Sessions)
                   .HasForeignKey(s => s.WorkerId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            // Session → Admin
            builder.Entity<Session>()
                   .HasOne(s => s.Admin)
                   .WithMany(a => a.Sessions)
                   .HasForeignKey(s => s.AdminId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            // RolePermission
            builder.Entity<RolePermission>()
                   .HasOne(rp => rp.Role)
                   .WithMany()
                   .HasForeignKey(rp => rp.RoleId);

            builder.Entity<RolePermission>()
                   .HasOne(rp => rp.Permission)
                   .WithMany()
                   .HasForeignKey(rp => rp.PermissionId);

            // UserRole
            builder.Entity<UserRole>()
                   .HasOne(ur => ur.User)
                   .WithMany()
                   .HasForeignKey(ur => ur.UserId);

            builder.Entity<UserRole>()
                   .HasOne(ur => ur.Role)
                   .WithMany()
                   .HasForeignKey(ur => ur.RoleId);
        }

    }
}
