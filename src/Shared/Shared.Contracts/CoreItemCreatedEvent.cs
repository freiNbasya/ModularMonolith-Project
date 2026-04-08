namespace Practice4.Shared.Contracts;

/// <summary>
/// Integration event: <c>core-item.created</c>.
/// </summary>
public sealed record CoreItemCreatedEvent
{
    public Guid EventId { get; init; }
    public DateTime OccurredAt { get; init; }
    public string CorrelationId { get; init; } = string.Empty;
    public Guid CoreItemId { get; init; }
    public Guid OwnerUserId { get; init; }
    public string Summary { get; init; } = string.Empty;
}
