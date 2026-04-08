namespace NotificationService.Persistence;

public sealed class NotificationEntity
{
    public Guid EventId { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string Payload { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; }
}
