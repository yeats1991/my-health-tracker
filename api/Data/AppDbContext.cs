using HealthTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthTracker.Api.Data;

/// <summary>
/// SQLite 的 EF Core 進入點。只有 Repository 與啟動時的 Seeder 應該注入它。
/// </summary>
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<PatientProfile> Patients => Set<PatientProfile>();

    public DbSet<LabItemDefinition> LabItems => Set<LabItemDefinition>();

    public DbSet<LabResult> LabResults => Set<LabResult>();

    public DbSet<BloodPressureRecord> BloodPressures => Set<BloodPressureRecord>();

    public DbSet<LabReportImage> LabReportImages => Set<LabReportImage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PatientProfile>(entity =>
        {
            entity.ToTable("patients");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(40).IsRequired();
            entity.Property(item => item.Phone).HasMaxLength(20).IsRequired();
            entity.Property(item => item.Gender).HasConversion<int>();
        });

        modelBuilder.Entity<LabItemDefinition>(entity =>
        {
            entity.ToTable("lab_items");
            entity.HasKey(item => item.Code);
            entity.Property(item => item.Code).HasMaxLength(16);
            entity.Property(item => item.Name).HasMaxLength(40).IsRequired();
            entity.Property(item => item.Unit).HasMaxLength(20).IsRequired();
            entity.Property(item => item.NormalMin).HasPrecision(18, 4);
            entity.Property(item => item.NormalMax).HasPrecision(18, 4);
        });

        modelBuilder.Entity<LabResult>(entity =>
        {
            entity.ToTable("lab_results");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.ItemCode).HasMaxLength(16).IsRequired();
            entity.Property(item => item.Value).HasPrecision(18, 4);
            entity.HasIndex(item => new { item.ItemCode, item.MeasuredOn }).IsUnique();
            entity.HasOne<LabItemDefinition>()
                .WithMany()
                .HasForeignKey(item => item.ItemCode)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BloodPressureRecord>(entity =>
        {
            entity.ToTable("blood_pressures");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Period).HasConversion<int>();
            entity.HasIndex(item => item.MeasuredOn);
            entity.HasIndex(item => new { item.MeasuredOn, item.Period });
        });

        modelBuilder.Entity<LabReportImage>(entity =>
        {
            entity.ToTable("lab_report_images");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.OriginalFileName).HasMaxLength(260).IsRequired();
            entity.Property(item => item.StoredFileName).HasMaxLength(260).IsRequired();
            entity.Property(item => item.StoredRelativePath).HasMaxLength(500).IsRequired();
            entity.Property(item => item.ContentType).HasMaxLength(100).IsRequired();
            entity.HasIndex(item => item.UploadedAtUtc);
            entity.HasIndex(item => item.UploadedAtLocal);
        });
    }
}
