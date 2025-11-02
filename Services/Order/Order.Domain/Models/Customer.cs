using Order.Domain.Abstractions;
using Order.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Domain.Models
{
    public class Customer : Entity<CustomerId>
    {
        public string Email { get; private set; } = default!;
        public string Name { get; private set; } = default!;

        public static Customer Create(CustomerId customerId, string name, string email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);

            var customer = new Customer()
            {
                Id = customerId,
                Name = name,
                Email = email
            };
            return customer;
        }
    }
}
