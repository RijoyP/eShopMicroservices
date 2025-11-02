using Order.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Order.Domain.Models;

namespace Order.Domain.Events
{
    public record OrderCreatedEvent(Order.Domain.Models.Order order) : IDomainEvent;
}
