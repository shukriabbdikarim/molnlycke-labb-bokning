using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class LabDbContext : DbContext
{
    public LabDbContext(DbContextOptions<LabDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Laboratory> Laboratories => Set<Laboratory>();
    public DbSet<LabAssignment> LabAssignments => Set<LabAssignment>();
    public DbSet<Instrument> Instruments => Set<Instrument>();
    public DbSet<Training> Trainings => Set<Training>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Email).HasMaxLength(254);

        modelBuilder.Entity<User>()
            .Property(u => u.Name).HasMaxLength(100);

        modelBuilder.Entity<Laboratory>()
            .HasIndex(l => l.Name).IsUnique();

        modelBuilder.Entity<LabAssignment>()
            .HasKey(a => new { a.UserId, a.LaboratoryId });

        modelBuilder.Entity<LabAssignment>()
            .HasOne<User>().WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LabAssignment>()
            .HasOne<Laboratory>().WithMany()
            .HasForeignKey(a => a.LaboratoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Instrument>()
            .HasOne<Laboratory>().WithMany()
            .HasForeignKey(i => i.LaboratoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Training>()
            .HasOne<User>().WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Training>()
            .HasOne<Instrument>().WithMany()
            .HasForeignKey(t => t.InstrumentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Training>()
            .HasOne<User>().WithMany()
            .HasForeignKey(t => t.GrantedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Training>()
            .HasOne<User>().WithMany()
            .HasForeignKey(t => t.RevokedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Training>()
            .HasIndex(t => new { t.UserId, t.InstrumentId })
            .IsUnique()
            .HasFilter("\"RevokedAtUtc\" IS NULL");
    }
}
