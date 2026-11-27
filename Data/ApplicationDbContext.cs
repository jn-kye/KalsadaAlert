using KalsadaAlert.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Hazard> Hazards => Set<Hazard>();
    public DbSet<Confirmation> Confirmations => Set<Confirmation>();
    public DbSet<AlertSubscription> AlertSubscriptions => Set<AlertSubscription>();
    public DbSet<AlertNotification> AlertNotifications => Set<AlertNotification>();
    public DbSet<StatusHistory> StatusHistories => Set<StatusHistory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Confirmation>()
            .HasIndex(c => new { c.HazardId, c.UserId })
            .IsUnique();

        builder.Entity<AlertNotification>()
            .HasIndex(n => new { n.HazardId, n.UserId })
            .IsUnique();

        builder.Entity<Hazard>()
            .HasIndex(h => new { h.Status, h.Severity, h.HazardType, h.CreatedAt });

        builder.Entity<Hazard>()
            .HasOne(h => h.Reporter)
            .WithMany()
            .HasForeignKey(h => h.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StatusHistory>()
            .HasOne(s => s.Hazard)
            .WithMany()
            .HasForeignKey(s => s.HazardId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StatusHistory>()
            .HasOne(s => s.ChangedBy)
            .WithMany()
            .HasForeignKey(s => s.ChangedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AlertNotification>()
            .HasOne(n => n.Hazard)
            .WithMany()
            .HasForeignKey(n => n.HazardId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AlertNotification>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
