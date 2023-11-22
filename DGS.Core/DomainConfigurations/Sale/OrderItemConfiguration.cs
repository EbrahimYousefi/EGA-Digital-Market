using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItem", "sale");

            builder
              .HasOne(p => p.ProductUser)
              .WithMany(p => p.OrderItems)
              .HasForeignKey(p => p.ProductUserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.Order)
              .WithMany(p => p.OrderItems)
              .HasForeignKey(p => p.OrderId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.PriceDiscount)
              .WithMany(p => p.OrderItems)
              .HasForeignKey(p => p.PriceDiscountId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.ProductKey)
              .WithMany(p => p.OrderItems)
              .HasForeignKey(p => p.ProductKeyId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.ProductUserPriceHistory)
              .WithMany(p => p.OrderItems)
              .HasForeignKey(p => p.ProductUserPriceHistoryId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.ProfitRangeHistory)
              .WithMany(p => p.OrderItems)
              .HasForeignKey(p => p.ProfitRangeHistoryId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
