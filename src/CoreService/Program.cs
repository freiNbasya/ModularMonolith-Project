using System.Text.Json;
using CoreService;
using CoreService.Contracts;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Modules.Core.Application.CoreItems;
using Modules.Core.Application.CoreItems.Commands;
using Modules.Core.Application.Integration;
using Modules.Core.Application.Users;
using Modules.Core.Domain;
using Modules.Core.Domain.CoreItems;
using Modules.Core.Infrastructure;
using Modules.Core.Infrastructure.Messaging;
using Modules.Core.Infrastructure.Persistence;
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

var connectionString = builder.Configuration.GetConnectionString("CoreDb")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__CoreDb")
    ?? throw new InvalidOperationException(
        "Database connection is not configured. Set ConnectionStrings:CoreDb or environment variable ConnectionStrings__CoreDb.");

builder.Services.AddCoreInfrastructure(connectionString);
builder.Services.AddUsersServiceClient(builder.Configuration);

var useMessaging = !builder.Environment.IsEnvironment("Testing");
builder.Services.AddHttpContextAccessor();
builder.Services.AddCoreMessagePublishing(builder.Configuration, useMessaging);
if (useMessaging)
{
    builder.Services.AddScoped<ICorrelationIdAccessor, HttpCorrelationIdAccessor>();
}
else
{
    builder.Services.AddSingleton<ICorrelationIdAccessor, TestingCorrelationIdAccessor>();
}

builder.Services.AddScoped<CoreItemService>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CoreDbContext>();
    db.Database.Migrate();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        var ex = feature?.Error;
        if (ex is null)
            return;

        (int status, string title) = ex switch
        {
            DuplicateActiveCoreItemException => (StatusCodes.Status409Conflict, ex.Message),
            CoreItemNotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            UserReferenceNotFoundException => (StatusCodes.Status400BadRequest, "Referenced user does not exist."),
            UsersServiceUnavailableException => (StatusCodes.Status503ServiceUnavailable, ex.Message),
            DomainException => (StatusCodes.Status400BadRequest, ex.Message),
            InvalidOperationException => (StatusCodes.Status400BadRequest, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred."),
        };

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = title });
    });
});

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTimeOffset.UtcNow }))
    .WithName("Health")
    .WithTags("Health");

app.MapPost("/core-items", async (CreateCoreItemRequest body, CoreItemService service, CancellationToken ct) =>
{
    var cmd = new CreateCoreItemCommand(body.Title, body.Price, body.OwnerUserId);
    var dto = await service.CreateAsync(cmd, ct);
    return Results.Created($"/core-items/{dto.Id}", dto);
})
.WithTags("CoreItems");

app.MapGet("/core-items/{id:guid}", async (Guid id, CoreItemService service, CancellationToken ct) =>
{
    var dto = await service.GetByIdAsync(CoreItemId.From(id), ct);
    return dto is null ? Results.NotFound() : Results.Ok(dto);
})
.WithTags("CoreItems");

static async Task<IResult> PatchCoreItemDetails(
    Guid id,
    UpdateCoreItemDetailsRequest body,
    CoreItemService service,
    CancellationToken ct)
{
    var cmd = new UpdateCoreItemInStockCommand(CoreItemId.From(id), body.InStock);
    var dto = await service.UpdateInStockAsync(cmd, ct);
    return Results.Ok(dto);
}

app.MapPatch("/core-items/{id:guid}", PatchCoreItemDetails).WithTags("CoreItems");
app.MapPatch("/core-items/{id:guid}/status", PatchCoreItemDetails).WithTags("CoreItems");

try
{
    Log.Information("Starting Core Service");
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
