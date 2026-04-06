using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Formatting.Compact;
using UsersService.Contracts;
using UsersService.Domain;
using UsersService.Persistence;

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

var connectionString = builder.Configuration.GetConnectionString("UsersDb")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__UsersDb")
    ?? throw new InvalidOperationException(
        "Database connection is not configured. Set ConnectionStrings:UsersDb or environment variable ConnectionStrings__UsersDb.");

builder.Services.AddDbContext<UsersDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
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
            ArgumentException => (StatusCodes.Status400BadRequest, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred."),
        };

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = title });
    });
});

static IResult UsersServiceHealth() =>
    Results.Ok(new { status = "Healthy", service = "Users", timestamp = DateTimeOffset.UtcNow });

// Direct (container / internal probes)
app.MapGet("/health", UsersServiceHealth).WithTags("Health");
// Via gateway: /users/health is forwarded with path unchanged
app.MapGet("/users/health", UsersServiceHealth).WithTags("Health");

app.MapPost("/users", async (CreateUserRequest body, UsersDbContext db, CancellationToken ct) =>
{
    User domainUser;
    try
    {
        domainUser = new User(Guid.NewGuid(), body.DisplayName);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }

    var entity = new UserEntity { Id = domainUser.UserId, DisplayName = domainUser.DisplayName };
    db.Users.Add(entity);
    await db.SaveChangesAsync(ct);

    return Results.Created($"/users/{entity.Id}", new UserResponse(entity.Id, entity.DisplayName));
})
.WithTags("Users");

app.MapGet("/users/{id:guid}", async (Guid id, UsersDbContext db, CancellationToken ct) =>
{
    var entity = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
    return entity is null
        ? Results.NotFound()
        : Results.Ok(new UserResponse(entity.Id, entity.DisplayName));
})
.WithTags("Users");

try
{
    Log.Information("Starting Users Service");
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
