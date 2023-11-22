using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class OrderItemRefundConfiguration : IEntityTypeConfiguration<OrderItemRefund>
    {
        public void Configure(EntityTypeBuilder<OrderItemRefund> builder)
        {
            builder.ToTable("OrderItemRefund", "sale");

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.OrderItemRefunds)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.OrderItem)
              .WithMany(p => p.OrderItemRefunds)
              .HasForeignKey(p => p.OrderItemId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
