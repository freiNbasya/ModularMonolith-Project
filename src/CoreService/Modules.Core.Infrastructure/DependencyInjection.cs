using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Modules.Core.Application.CoreItems;
using Modules.Core.Application.Users;
using Modules.Core.Infrastructure.Persistence;
using Modules.Core.Infrastructure.Users;

namespace Modules.Core.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCoreInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CoreDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ICoreItemRepository, CoreItemRepository>();
        return services;
    }

    public static IServiceCollection AddUsersServiceClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<UsersServiceOptions>(configuration.GetSection(UsersServiceOptions.SectionName));

        services.AddHttpClient<IUsersServiceClient, UsersServiceHttpClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<UsersServiceOptions>>().Value;
            if (string.IsNullOrWhiteSpace(options.BaseUrl))
                throw new InvalidOperationException("UsersService:BaseUrl is not configured.");
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
