using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Core.Application.Integration;
using Modules.Core.Infrastructure.Messaging;
using Practice4.Shared.Contracts;

namespace Modules.Core.Infrastructure;

public static class CoreMessagingDependencyInjection
{
    public static IServiceCollection AddCoreMessagePublishing(
        this IServiceCollection services,
        IConfiguration configuration,
        bool useMassTransit)
    {
        if (!useMassTransit)
        {
            services.AddSingleton<ICoreItemCreatedEventPublisher, NoOpCoreItemCreatedEventPublisher>();
            return services;
        }

        services.AddMassTransit(bus =>
        {
            bus.UsingRabbitMq((context, cfg) =>
            {
                var host = configuration["RabbitMQ:Host"] ?? "localhost";
                var username = configuration["RabbitMQ:Username"] ?? "guest";
                var password = configuration["RabbitMQ:Password"] ?? "guest";

                cfg.Host(host, "/", h =>
                {
                    h.Username(username);
                    h.Password(password);
                });

                cfg.Message<CoreItemCreatedEvent>(x => x.SetEntityName("core-item.created"));
            });
        });

        services.AddScoped<ICoreItemCreatedEventPublisher, MassTransitCoreItemCreatedEventPublisher>();
        return services;
    }
}
