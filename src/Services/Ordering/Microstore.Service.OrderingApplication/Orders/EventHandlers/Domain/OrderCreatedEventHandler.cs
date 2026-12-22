namespace Microstore.Service.OrderingApplication.Orders.EventHandlers.Domain;

public partial class OrderCreatedEventHandler
    (IPublishEndpoint publisher, IFeatureManager featureManager, ILogger<OrderCreatedEventHandler> logger)
    : INotificationHandler<OrderCreatedEvent>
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

    public async Task Handle(OrderCreatedEvent domainEvent, CancellationToken cancellationToken)
    {
        LogDomainEventHandled(logger, domainEvent.GetType().Name);
        if (await featureManager.IsEnabledAsync("OrderFullfilment"))
        {
            OrderDto orderCreatedIntegrationEvent = domainEvent.Order.ToOrderDto();
            await publisher.Publish(orderCreatedIntegrationEvent, cancellationToken);
        }
    }
}
