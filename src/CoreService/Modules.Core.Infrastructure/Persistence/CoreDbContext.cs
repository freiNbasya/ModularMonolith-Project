using Microsoft.EntityFrameworkCore;

namespace Modules.Core.Infrastructure.Persistence;

public sealed class CoreDbContext : DbContext
{
    public CoreDbContext(DbContextOptions<CoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<CoreItemEntity> CoreItems => Set<CoreItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<CoreItemEntity>();
        entity.ToTable("core_items");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Title).HasMaxLength(500).IsRequired();
        entity.Property(e => e.NormalizedTitle).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Price).HasPrecision(18, 2);
        entity.Property(e => e.OwnerUserId).IsRequired();
        entity.Property(e => e.InStock).IsRequired();

        entity.HasIndex(e => new { e.OwnerUserId, e.NormalizedTitle })
            .HasDatabaseName("ix_core_items_owner_normalized_title");
    }
}
