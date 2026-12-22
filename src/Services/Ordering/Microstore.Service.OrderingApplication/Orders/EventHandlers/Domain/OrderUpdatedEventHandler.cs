namespace Microstore.Service.OrderingApplication.Orders.EventHandlers.Domain;

public partial class OrderUpdatedEventHandler
    (ILogger<OrderUpdatedEventHandler> logger)
    : INotificationHandler<OrderUpdatedEvent>
{
    [LoggerMessage
    (
        EventId = 1,
        Level = LogLevel.Information,
        Message = "Domain Event handled: {DomainEvent}"
    )]
    private static partial void LogDomainEventHandled
    (
        ILogger logger,
        string domainEvent
    );

    public Task Handle(OrderUpdatedEvent notification, CancellationToken cancellationToken)
    {
        LogDomainEventHandled(logger, notification.GetType().Name);
        return Task.CompletedTask;
    }
}
