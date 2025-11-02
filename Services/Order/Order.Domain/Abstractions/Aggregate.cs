using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Domain.Abstractions
{
    public class Aggregate<T> : Entity<T>, IAggregate<T>
    {
        private readonly List<IDomainEvent> domainEvents = new();

        public IReadOnlyList<IDomainEvent> DomainEvents => domainEvents.AsReadOnly();

        public void AddDomainEvent(IDomainEvent domainEvent)
        {
            domainEvents.Add(domainEvent);
        }

        public IDomainEvent[] ClearDomainEvent()
        {
            IDomainEvent[] dequeEvents = domainEvents.ToArray();
            domainEvents.Clear();
            return dequeEvents;
        }
    }
}
