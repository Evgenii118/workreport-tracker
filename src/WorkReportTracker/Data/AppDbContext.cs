using Microsoft.EntityFrameworkCore;
using WorkReportTracker.Models;

namespace WorkReportTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<WorkTask> Tasks => Set<WorkTask>();

    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();

    public DbSet<AppSettings> Settings => Set<AppSettings>();

    public DbSet<ActiveTimerSession> ActiveTimerSessions => Set<ActiveTimerSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>()
            .HasIndex(x => x.Name);

        modelBuilder.Entity<WorkTask>()
            .HasOne(x => x.Project)
            .WithMany(x => x.Tasks)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TimeEntry>()
            .HasOne(x => x.Project)
            .WithMany(x => x.TimeEntries)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TimeEntry>()
            .HasOne(x => x.Task)
            .WithMany(x => x.TimeEntries)
            .HasForeignKey(x => x.TaskId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ActiveTimerSession>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<AppSettings>()
            .HasKey(x => x.Id);
    }
}
