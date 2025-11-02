using Microsoft.EntityFrameworkCore;
using Order.Application.Data;
using Order.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure.Data
{
    public class ApplicationDbContext: DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
             
        }

        public DbSet<Order.Domain.Models.Customer> Customers => Set<Order.Domain.Models.Customer>();
        public DbSet<Order.Domain.Models.Order> Orders => Set<Order.Domain.Models.Order>();
        public DbSet<Order.Domain.Models.OrderItem> OrderItems => Set<Order.Domain.Models.OrderItem>();
        public DbSet<Order.Domain.Models.Product> Products => Set<Order.Domain.Models.Product>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }
    }
}
