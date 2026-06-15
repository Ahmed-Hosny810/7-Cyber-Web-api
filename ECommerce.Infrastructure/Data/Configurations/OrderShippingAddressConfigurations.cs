using ECommerce.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Data.Configurations
{
    public class OrderShippingAddressConfigurations : IEntityTypeConfiguration<ShippingAddress>
    {
        public void Configure(EntityTypeBuilder<ShippingAddress> builder)
        {
            builder.HasKey(sa=>sa.OrderId);

            builder.HasOne<Order>(sa => sa.Order)
                 .WithOne(o => o.ShippingAddress)
                 .HasForeignKey<ShippingAddress>(sa => sa.OrderId);

            builder.Property(sa => sa.FullName).IsRequired();
            builder.Property(sa => sa.Email).IsRequired();
            builder.Property(sa => sa.Phone).IsRequired();
            builder.Property(sa => sa.AddressLine1).IsRequired();
            builder.Property(sa => sa.City).IsRequired();
            builder.Property(sa => sa.State).IsRequired();
            builder.Property(sa => sa.ZipCode).IsRequired();
            builder.Property(sa => sa.Country).IsRequired();
        }
    }
}
