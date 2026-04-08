using System.Text.Json;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NotificationService.Persistence;
using Practice4.Shared.Contracts;

namespace NotificationService.Consumers;

public sealed class CoreItemCreatedConsumer(
    NotificationsDbContext db,
    ILogger<CoreItemCreatedConsumer> logger) : IConsumer<CoreItemCreatedEvent>
{
    public async Task Consume(ConsumeContext<CoreItemCreatedEvent> context)
    {
        var message = context.Message;
        var payloadJson = JsonSerializer.Serialize(message);

        try
        {
            db.Notifications.Add(new NotificationEntity
            {
                EventId = message.EventId,
                CorrelationId = message.CorrelationId,
                Payload = payloadJson,
                CreatedAt = DateTimeOffset.UtcNow
            });
            await db.SaveChangesAsync(context.CancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            logger.LogInformation(
                "Duplicate core-item.created event {EventId}, treating as already processed.",
                message.EventId);
        }
    }

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException pg && pg.SqlState == "23505";
}
