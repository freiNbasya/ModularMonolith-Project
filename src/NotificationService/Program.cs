using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationService.Consumers;
using NotificationService.Persistence;
using Practice4.Shared.Contracts;
using Serilog;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://+:8080");

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console(new RenderedCompactJsonFormatter());
});

var connectionString = builder.Configuration.GetConnectionString("NotificationsDb")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__NotificationsDb")
    ?? throw new InvalidOperationException(
        "Database connection is not configured. Set ConnectionStrings:NotificationsDb or environment variable ConnectionStrings__NotificationsDb.");

builder.Services.AddDbContext<NotificationsDbContext>(options =>
    options.UseNpgsql(connectionString));

var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
var rabbitUser = builder.Configuration["RabbitMQ:Username"] ?? "guest";
var rabbitPass = builder.Configuration["RabbitMQ:Password"] ?? "guest";

builder.Services.AddMassTransit(bus =>
{
    bus.AddConsumer<CoreItemCreatedConsumer>();

    bus.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPass);
        });

        cfg.Message<CoreItemCreatedEvent>(x => x.SetEntityName("core-item.created"));

        cfg.ReceiveEndpoint("notification-service-core-item-created", e =>
        {
            e.ConfigureConsumer<CoreItemCreatedConsumer>(context);
        });
    });
});

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
    db.Database.Migrate();
}

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "Notifications", timestamp = DateTimeOffset.UtcNow }))
    .WithTags("Health");

try
{
    Log.Information("Starting Notification Service");
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
