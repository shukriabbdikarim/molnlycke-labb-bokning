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
    public DbSet<FaultReport> FaultReports => Set<FaultReport>();
    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Availability> Availabilities => Set<Availability>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<FaultReport>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Description)
                .IsRequired().HasMaxLength(1000);

            entity.HasOne<Instrument>().WithMany()
                .HasForeignKey(x => x.InstrumentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.ReportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.ResolvedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new
                { x.InstrumentId, x.ReportedAtUtc });
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Message)
                .IsRequired().HasMaxLength(1000);

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Booking>().WithMany()
                .HasForeignKey(x => x.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<FaultReport>().WithMany()
                .HasForeignKey(x => x.FaultReportId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new
                { x.UserId, x.ReadAtUtc });
        });

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Email).HasMaxLength(254);

        modelBuilder.Entity<User>()
            .Property(u => u.Name).HasMaxLength(100);

        modelBuilder.Entity<Booking>()
            .HasOne<User>().WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne<Instrument>().WithMany()
            .HasForeignKey(b => b.InstrumentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasIndex(b => new { b.InstrumentId, b.StartUtc, b.EndUtc });

        modelBuilder.Entity<Booking>()
            .HasIndex(b => new { b.UserId, b.StartUtc });

        modelBuilder.Entity<Availability>()
            .HasOne<Instrument>().WithMany()
            .HasForeignKey(a => a.InstrumentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Availability>()
            .HasIndex(a => new { a.InstrumentId, a.Day, a.StartHour })
            .IsUnique();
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


