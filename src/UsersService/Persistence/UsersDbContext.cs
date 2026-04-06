using Microsoft.EntityFrameworkCore;

namespace UsersService.Persistence;

public sealed class UsersDbContext : DbContext
{
    public UsersDbContext(DbContextOptions<UsersDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserEntity> Users => Set<UserEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<UserEntity>();
        entity.ToTable("users");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DisplayName).HasMaxLength(500).IsRequired();
    }
}
