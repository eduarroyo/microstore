namespace BuildingBlocks.Messaging;

public record IntegrationEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.Now;
    public string EventType => GetType().AssemblyQualifiedName ?? string.Empty;
}
