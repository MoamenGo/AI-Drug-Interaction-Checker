#nullable enable

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DrugInteractionChecker.Infrastructure.Data;

/// <summary>
/// Application database context with Identity support and entity configurations.
/// </summary>
public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Drug> Drugs => Set<Drug>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<InteractionRecord> InteractionRecords => Set<InteractionRecord>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Drug configuration
        builder.Entity<Drug>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.GenericName).HasMaxLength(200);
            entity.Property(e => e.NdcCode).HasMaxLength(50);
            entity.Property(e => e.DrugClass).HasMaxLength(100);
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.NdcCode);
        });

        // Patient configuration
        builder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.MedicalRecordNumber).HasMaxLength(50);
            entity.HasIndex(e => e.MedicalRecordNumber).IsUnique();

            entity.HasMany(e => e.Medications)
                  .WithMany(e => e.Patients)
                  .UsingEntity(j => j.ToTable("PatientDrugs"));
        });

        // InteractionRecord configuration
        builder.Entity<InteractionRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Drug1Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Drug2Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Severity)
                  .HasConversion<string>()
                  .HasMaxLength(20);
            entity.Property(e => e.Mechanism).HasMaxLength(2000);
            entity.Property(e => e.Recommendation).HasMaxLength(2000);
            entity.Property(e => e.PatientExplanation).HasMaxLength(2000);
            entity.Property(e => e.CheckedBy).HasMaxLength(200);

            entity.HasOne(e => e.Patient)
                  .WithMany(p => p.InteractionRecords)
                  .HasForeignKey(e => e.PatientId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.CheckedAt);
            entity.HasIndex(e => new { e.Drug1Name, e.Drug2Name });
        });

        // AuditLog configuration
        builder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PerformedBy).HasMaxLength(200);
            entity.Property(e => e.Details).HasMaxLength(4000);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.HasIndex(e => e.PerformedAt);
        });

        // AppUser configuration
        builder.Entity<AppUser>(entity =>
        {
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.Role).HasMaxLength(50);
        });
    }
}
