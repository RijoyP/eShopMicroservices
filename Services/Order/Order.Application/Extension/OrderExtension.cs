using Order.Application.Dtos;

namespace Order.Application.Extension
{
    public static class OrderExtension
    {
        public static IEnumerable<OrderDto> ToOrderDtoList(this IEnumerable<Domain.Models.Order> orders)
        {
            return orders.Select(order => new OrderDto(
                    Id: order.Id.Value,
                    CustomerId: order.CustomerId.Value,
                    OrderName: order.OrderName.Value,
                    ShippingAddress: new AddressDto(
                     order.ShippingAddress.FirstName,
                     order.ShippingAddress.LastName,
                     order.ShippingAddress.EmailAddress,
                     order.ShippingAddress.AddressLine,
                     order.ShippingAddress.Country,
                     order.ShippingAddress.State,
                     order.ShippingAddress.PostalCode
                    ),
                    BillingAddress: new AddressDto(
                     order.BillingAddress.FirstName,
                     order.BillingAddress.LastName,
                     order.BillingAddress.EmailAddress,
                     order.BillingAddress.AddressLine,
                     order.BillingAddress.Country,
                     order.BillingAddress.State,
                     order.BillingAddress.PostalCode
                    ),
                    Payment: new PaymentDto(
                        order.Payment.CardName,
                        order.Payment.CardNumber,
                        order.Payment.Expiration,
                        order.Payment.Cvv,
                        order.Payment.PaymentMethod
                       ),
                    Status: order.Status,
                    OrderItems: order.OrderItems.Select(oi => new OrderItemDto(oi.OrderId.Value, oi.ProductId.Value, oi.Quantity, oi.Price)).ToList()
                ));
        }

        public static OrderDto ToOrderDto(this Order.Domain.Models.Order order)
        {
            return DtoFromOrder(order);
        }

        private static OrderDto DtoFromOrder(Domain.Models.Order order)
        {
            return new OrderDto(
                         Id: order.Id.Value,
                         CustomerId: order.CustomerId.Value,
                         OrderName: order.OrderName.Value,
                         ShippingAddress: new AddressDto(order.ShippingAddress.LastName, order.ShippingAddress.FirstName, order.ShippingAddress.EmailAddress, order.ShippingAddress.AddressLine, order.ShippingAddress.Country, order.ShippingAddress.State, order.ShippingAddress.PostalCode),
                         BillingAddress: new AddressDto(order.BillingAddress.LastName, order.BillingAddress.FirstName, order.BillingAddress.EmailAddress, order.BillingAddress.AddressLine, order.BillingAddress.Country, order.BillingAddress.State, order.BillingAddress.PostalCode),
                         Payment: new PaymentDto(order.Payment.CardName, order.Payment.CardNumber, order.Payment.Expiration, order.Payment.Cvv, order.Payment.PaymentMethod),
                         Status: order.Status,
                         OrderItems: order.OrderItems.Select(oi => new OrderItemDto(oi.OrderId.Value, oi.ProductId.Value, oi.Quantity, oi.Price)).ToList()
                         ); ;
        }
    }
}
