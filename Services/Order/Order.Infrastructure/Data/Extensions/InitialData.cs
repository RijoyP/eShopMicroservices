using Order.Domain.Models;
using Order.Domain.ValueObject;

namespace Order.Infrastructure.Data.Extensions
{
    internal class InitialData
    {
        public static IEnumerable<Customer> Customers =>
        new List<Customer>
        {
            Customer.Create(CustomerId.Of(Guid.NewGuid()), "test1", "test1@gmail.com"),
            Customer.Create(CustomerId.Of(Guid.NewGuid()), "test2", "test2@gmail.com")
        };

        public static IEnumerable<Product> Products =>
        new List<Product>
        {
            Product.Create(ProductId.Of(Guid.NewGuid()), "IPhone", 19000),
            Product.Create(ProductId.Of(Guid.NewGuid()), "Samsung", 12000),
            Product.Create(ProductId.Of(Guid.NewGuid()), "Nokia", 8000)
        };
    }
}