using BuildingBlocksMessaging.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Order.Application.Dtos;
using Order.Application.Orders.Commands.CreateOrder;

namespace Order.Application.Orders.EventHandlers.Integration
{
    public class BasketCheckoutEventHandler(ISender sender, ILogger<BasketCheckoutEventHandler> logger) : IConsumer<BasketCheckoutEvent>
    {
        public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
        {
            logger.LogInformation("BasketCheckoutEventHandler Invoked");

            var command = MapToCreateOrderCommand(context.Message);
            await sender.Send(command);

        }

        private CreateOrderCommand MapToCreateOrderCommand(BasketCheckoutEvent message)
        {
            var addressDto = new AddressDto(message.LastName, message.FirstName, message.EmailAddress, message.AddressLine, message.Country, message.State, message.ZipCode);
            var payment = new PaymentDto(message.CardName, message.CardNumber, message.Expiration, message.Cvv, message.PaymentMethod);

            var orderId = Guid.NewGuid();

            var newOrder = new OrderDto(
                Id: orderId,
                CustomerId: message.CustomerId,
                OrderName: message.UserName,
                ShippingAddress: addressDto,
                BillingAddress: addressDto,
                Payment: payment,
                Status: Order.Domain.Enums.OrderStatus.Pending,
                OrderItems: message.OrderItems.Select(o => new OrderItemDto(orderId, o.ProductId, o.Quantity, o.Price)).ToList()
            );

            return new CreateOrderCommand(newOrder);


        }
    }
}
