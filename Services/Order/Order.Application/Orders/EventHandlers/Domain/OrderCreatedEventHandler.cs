using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using Order.Application.Extension;
using Order.Domain.Events;

namespace Order.Application.Orders.EventHandlers.Domain
{
    public class OrderCreatedEventHandler
        (IPublishEndpoint publishEndpoint, IFeatureManager featureManager, ILogger<OrderCreatedEventHandler> logger)
        : INotificationHandler<OrderCreatedEvent>
    {
        public async Task Handle(OrderCreatedEvent domainEvent, CancellationToken cancellationToken)
        {
            logger.LogInformation("Domain Create Event Hanlded");
            if (await featureManager.IsEnabledAsync("OrderFullfilment"))
            {
                var orderCreatedItegrationEvent = domainEvent.order.ToOrderDto();

                await publishEndpoint.Publish(orderCreatedItegrationEvent, cancellationToken);
            }
        }
    }
}
