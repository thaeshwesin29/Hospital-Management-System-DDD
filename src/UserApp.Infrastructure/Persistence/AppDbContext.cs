using Microsoft.EntityFrameworkCore;
using UserApp.Domain.Users;
using UserApp.Domain.Products;
using UserApp.Infrastructure.Persistence.Configurations;
using UserApp.Domain.Funs;
using UserApp.Domain.Tables;
using UserApp.Domain.Roles;
using UserApp.Domain.Dashboards;
using UserApp.Domain.Permissions;
using UserApp.Domain.Profiles;

namespace UserApp.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // ==================== DBSets ====================
    public DbSet<Product> Products => Set<Product>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

// ================= AUTO DBSETS =================
// <AUTO-DBSET-START>

public DbSet<Fun> Funs => Set<Fun>();
public DbSet<Table> Tables => Set<Table>();
public DbSet<Role> Roles => Set<Role>();
public DbSet<Profile> Profiles { get; set; }
public DbSet<User> Users => Set<User>();
public DbSet<Dashboard> Dashboards => Set<Dashboard>();
public DbSet<Permission> Permissions => Set<Permission>();
public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

// <AUTO-DBSET-END>

   protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.ApplyConfiguration(new UserConfiguration());

    // Product config
    modelBuilder.Entity<Product>()
        .Property(p => p.Price)
        .HasPrecision(18, 2);

    // <AUTO-CONFIG-START>

    // Generator will insert configurations here

    // <AUTO-CONFIG-END>


    // ================= USER → ROLE =================
    modelBuilder.Entity<User>()
        .HasOne(u => u.Role)
        .WithMany()
        .HasForeignKey(u => u.RoleId)
        .OnDelete(DeleteBehavior.Restrict);

    // ================= ROLE ↔ PERMISSION =================
    modelBuilder.Entity<RolePermission>()
        .HasKey(rp => new { rp.RoleId, rp.PermissionId });

    modelBuilder.Entity<RolePermission>()
        .HasOne(rp => rp.Role)
        .WithMany()
        .HasForeignKey(rp => rp.RoleId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<RolePermission>()
        .HasOne(rp => rp.Permission)
        .WithMany()
        .HasForeignKey(rp => rp.PermissionId)
        .OnDelete(DeleteBehavior.Cascade);
}
}