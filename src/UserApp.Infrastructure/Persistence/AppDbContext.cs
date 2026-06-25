using Microsoft.EntityFrameworkCore;
using UserApp.Domain.Users;
using UserApp.Domain.Products;
using UserApp.Domain.Funs;
using UserApp.Domain.Tables;
using UserApp.Domain.Roles;
using UserApp.Domain.Dashboards;
using UserApp.Domain.Permissions;
using UserApp.Domain.Profiles;
using UserApp.Domain.Patients;
using UserApp.Infrastructure.Persistence.Configurations;
using UserApp.Domain.Doctors; // 👈 Make sure this using statement is at the top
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

    public DbSet<Fun> Funs => Set<Fun>();
    public DbSet<Table> Tables => Set<Table>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Dashboard> Dashboards => Set<Dashboard>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    // ✅ IMPORTANT FIX (Patient must be included like this)
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors { get; set; }

    // ==================== MODEL CONFIG ====================

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.ApplyConfiguration(new UserConfiguration());

        // Product precision config
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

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

        // ================= PATIENT CONFIG (IMPORTANT) =================
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("Patients");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Gender)
                .HasMaxLength(10);

            entity.Property(p => p.Phone)
                .HasMaxLength(20);

            entity.Property(p => p.NRC)
                .HasMaxLength(50);

            entity.Property(p => p.Address)
                .HasMaxLength(255);
        });

        // ================= AUTO CONFIG AREA =================
        // Generator will inject configurations here
    }
}