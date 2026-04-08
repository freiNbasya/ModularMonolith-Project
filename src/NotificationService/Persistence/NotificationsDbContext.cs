using Microsoft.EntityFrameworkCore;

namespace NotificationService.Persistence;

public sealed class NotificationsDbContext : DbContext
{
    public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options)
        : base(options)
    {
    }

    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<NotificationEntity>();
        entity.ToTable("notifications");
        entity.HasKey(e => e.EventId);
        entity.Property(e => e.EventId).ValueGeneratedNever();
        entity.Property(e => e.CorrelationId).HasMaxLength(256).IsRequired();
        entity.Property(e => e.Payload).HasColumnType("jsonb").IsRequired();
    }
}
