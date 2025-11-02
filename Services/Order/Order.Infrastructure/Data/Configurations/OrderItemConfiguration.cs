using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Models;
using Order.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id).HasConversion(
                OrderItemId => OrderItemId.Value,
                dbId => OrderItemId.Of(dbId));

            builder.HasOne<Product>().WithMany().HasForeignKey(o => o.ProductId);
            builder.Property(o => o.Price).IsRequired();
            builder.Property(o => o.Quantity).IsRequired();

        }
    }
}
