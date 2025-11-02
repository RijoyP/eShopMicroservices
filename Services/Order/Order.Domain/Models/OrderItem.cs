using Order.Domain.Abstractions;
using Order.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Domain.Models
{
    public class OrderItem: Entity<OrderItemId>
    {
        public OrderItem(OrderId orderId, ProductId productId, int quantity, decimal price)
        {
            Id = OrderItemId.Of(Guid.NewGuid());
            OrderId = orderId;
            ProductId = productId;  
            Price = price;
            Quantity = quantity;    
        }
        public OrderId OrderId { get; set; }
        public ProductId ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
