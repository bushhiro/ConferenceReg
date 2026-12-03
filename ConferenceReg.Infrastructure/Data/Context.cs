using ConferenceReg.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace ConferenceReg.Infrastructure.Data;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }

    public DbSet<Conference> Conferences { get; set; } = null!;
    public DbSet<Participant> Participants { get; set; } = null!;
    public DbSet<Registration> Registrations { get; set; } = null!;
    public DbSet<Report> Reports { get; set; } = null!;
    public DbSet<CoAuthor> CoAuthors { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Conference>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(300);
            entity.Property(c => c.Description).HasMaxLength(2000);
            entity.Property(c => c.Place).HasMaxLength(300);
        });

        modelBuilder.Entity<Participant>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.FullName).IsRequired().HasMaxLength(300);
            entity.Property(p => p.Workplace).HasMaxLength(300);
            entity.Property(p => p.AcademicDegree).HasMaxLength(100);
            entity.Property(p => p.AcademicTitle).HasMaxLength(100);
            entity.Property(p => p.Email).HasMaxLength(200);
            entity.Property(p => p.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<Registration>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.HasOne(r => r.Conference)
                .WithMany(c => c.Registrations)
                .HasForeignKey(r => r.ConferenceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.Participant)
                .WithMany(p => p.Registrations)
                .HasForeignKey(r => r.ParticipantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Участник регистрируется на конференцию только один раз
            entity.HasIndex(r => new { r.ConferenceId, r.ParticipantId }).IsUnique();
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Title).IsRequired().HasMaxLength(500);
            entity.Property(r => r.Annotation).HasMaxLength(4000);

            // Один доклад на одну регистрацию
            entity.HasOne(r => r.Registration)
                .WithOne(reg => reg.Report)
                .HasForeignKey<Report>(r => r.RegistrationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CoAuthor>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.HasOne(c => c.Report)
                .WithMany(r => r.CoAuthors)
                .HasForeignKey(c => c.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restrict: исключает несколько каскадных путей удаления к одной таблице;
            // записи о содокладчиках при удалении участника удаляет репозиторий
            entity.HasOne(c => c.Participant)
                .WithMany(p => p.CoAuthoredReports)
                .HasForeignKey(c => c.ParticipantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Один участник не может быть дважды указан содокладчиком в одном докладе
            entity.HasIndex(c => new { c.ReportId, c.ParticipantId }).IsUnique();
        });
    }
}
