using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Enums;
using Order.Domain.Models;
using Order.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order.Domain.Models.Order>
    {
        public void Configure(EntityTypeBuilder<Domain.Models.Order> builder)
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id).HasConversion(
                OrderId => OrderId.Value,
                dbId => OrderId.Of(dbId));

            builder.HasOne<Customer>().WithMany().HasForeignKey(o => o.CustomerId);

            builder.HasMany(o => o.OrderItems).WithOne().HasForeignKey(o => o.OrderId);

            builder.ComplexProperty(
                o => o.OrderName, nameBuilder =>
                {
                    nameBuilder.Property(p => p.Value).
                    HasColumnName(nameof(Order.Domain.Models.Order.OrderName)).
                   HasMaxLength(100).
                   IsRequired();

                });

            builder.ComplexProperty(
                o => o.ShippingAddress, shippingAddress =>
                {
                    shippingAddress.Property(p => p.FirstName).
                   HasMaxLength(50).
                   IsRequired();

                    shippingAddress.Property(p => p.LastName).
                   HasMaxLength(50).
                   IsRequired();

                    shippingAddress.Property(p => p.EmailAddress).
                   HasMaxLength(100).
                   IsRequired();

                    shippingAddress.Property(p => p.AddressLine).
                   HasMaxLength(200);

                    shippingAddress.Property(p => p.Country).
                   HasMaxLength(100);

                    shippingAddress.Property(p => p.State).
                   HasMaxLength(50);

                    shippingAddress.Property(p => p.PostalCode).
                   HasMaxLength(5);

                });

            builder.ComplexProperty(
                o => o.BillingAddress, billingAddress =>
                {
                    billingAddress.Property(p => p.FirstName).
                   HasMaxLength(50).
                   IsRequired();

                    billingAddress.Property(p => p.LastName).
                   HasMaxLength(50).
                   IsRequired();

                    billingAddress.Property(p => p.EmailAddress).
                   HasMaxLength(100).
                   IsRequired();

                    billingAddress.Property(p => p.AddressLine).
                   HasMaxLength(200);

                    billingAddress.Property(p => p.Country).
                   HasMaxLength(100);

                    billingAddress.Property(p => p.State).
                   HasMaxLength(50);

                    billingAddress.Property(p => p.PostalCode).
                   HasMaxLength(5);

                });

            builder.ComplexProperty(
                o => o.Payment, payment =>
                {
                    payment.Property(p => p.CardName).
                   HasMaxLength(50).
                   IsRequired();

                    payment.Property(p => p.CardNumber).
                   HasMaxLength(24).
                   IsRequired();

                    payment.Property(p => p.Cvv).
                    HasMaxLength(3).
                    IsRequired();

                    payment.Property(p => p.PaymentMethod);

                    payment.Property(p => p.Expiration).
                   HasMaxLength(10);

                });


            builder.Property(o => o.Status).
                HasDefaultValue(OrderStatus.Draft).
                HasConversion(
                 s => s.ToString(),
                 dbStatus => (OrderStatus)Enum.Parse(typeof(OrderStatus), dbStatus));
        }
    }
}
