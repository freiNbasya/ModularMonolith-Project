using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace UsersService.Persistence;

public sealed class UsersDbContextFactory : IDesignTimeDbContextFactory<UsersDbContext>
{
    public UsersDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("USERS_DESIGN_TIME_CONNECTION")
            ?? "Host=localhost;Port=5432;Database=practice4_users;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<UsersDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        return new UsersDbContext(optionsBuilder.Options);
    }
}
