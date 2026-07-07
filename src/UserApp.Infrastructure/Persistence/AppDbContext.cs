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
using UserApp.Domain.Doctors;
using UserApp.Domain.Appointments;
using UserApp.Domain.AuditLogs;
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
    
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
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


        modelBuilder.Entity<RefreshToken>(entity =>
{
    entity.ToTable("RefreshTokens");

    entity.HasKey(x => x.Id);

    entity.Property(x => x.Token)
        .IsRequired()
        .HasMaxLength(500);

    entity.Property(x => x.UserId)
        .IsRequired();

    entity.Property(x => x.CreatedAt)
        .IsRequired();

    entity.Property(x => x.ExpiresAt)
        .IsRequired();

    entity.Property(x => x.IsRevoked)
        .IsRequired();
});

modelBuilder.Entity<Doctor>(entity =>
{
    entity.ToTable("Doctors");
    entity.HasKey(x => x.Id);

    entity.Property(x => x.UserId).IsRequired();
});

modelBuilder.Entity<Appointment>(entity =>
{
    entity.ToTable("Appointments");

    entity.HasKey(x => x.Id);

    entity.Property(x => x.AppointmentNo).IsRequired().HasMaxLength(50);
    entity.Property(x => x.PatientId).IsRequired();
    entity.Property(x => x.DoctorId).IsRequired();
    entity.Property(x => x.StartTime).IsRequired();
    entity.Property(x => x.EndTime).IsRequired();
    entity.Property(x => x.Status).IsRequired().HasMaxLength(20);
    entity.Property(x => x.VisitType).HasMaxLength(50);
    entity.Property(x => x.Reason).HasMaxLength(255);
    entity.Property(x => x.Notes).HasMaxLength(500);
    entity.Property(x => x.Fee).HasPrecision(18, 2);
    entity.Property(x => x.IsActive).IsRequired();
    entity.Property(x => x.CreatedBy).IsRequired();
    entity.Property(x => x.UpdatedBy).IsRequired();
    entity.Property(x => x.CreatedAt).IsRequired();
    entity.Property(x => x.UpdatedAt);
    entity.Property(x => x.DeletedAt);
});

modelBuilder.Entity<AuditLog>(entity =>
{
    entity.ToTable("AuditLogs");
    entity.HasKey(x => x.Id);
    entity.Property(x => x.EntityName).IsRequired().HasMaxLength(100);
    entity.Property(x => x.EntityId).IsRequired().HasMaxLength(100);
    entity.Property(x => x.Action).IsRequired().HasMaxLength(50);
    entity.Property(x => x.Changes).HasColumnType("json");
    entity.Property(x => x.ChangedByUserName).IsRequired().HasMaxLength(150);
    entity.Property(x => x.CreatedAt).IsRequired();
});

        // ================= AUTO CONFIG AREA =================
        // Generator will inject configurations here
    }
}