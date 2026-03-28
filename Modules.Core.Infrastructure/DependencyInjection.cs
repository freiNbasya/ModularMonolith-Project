using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Modules.Core.Application.CoreItems;
using Modules.Core.Infrastructure.Persistence;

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
}
