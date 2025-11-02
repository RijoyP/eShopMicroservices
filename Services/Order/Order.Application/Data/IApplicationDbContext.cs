using Microsoft.EntityFrameworkCore;
using Order.Domain.Models;

namespace Order.Application.Data
{
    public interface IApplicationDbContext
    {
        DbSet<Product> Products { get; }
        DbSet<Order.Domain.Models.Order> Orders { get; }
        DbSet<Customer> Customers { get; }
        DbSet<OrderItem> OrderItems { get; }

        Task<int> SaveChangesAsync(CancellationToken token);
    }
}
