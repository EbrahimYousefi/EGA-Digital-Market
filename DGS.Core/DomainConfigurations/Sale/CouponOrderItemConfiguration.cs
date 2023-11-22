using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class CouponOrderItemConfiguration : IEntityTypeConfiguration<CouponOrderItem>
    {
        public void Configure(EntityTypeBuilder<CouponOrderItem> builder)
        {
            builder.ToTable("CouponOrderItem", "sale");

            builder
              .HasOne(p => p.OrderItem)
              .WithMany(p => p.CouponOrderItems)
              .HasForeignKey(p => p.OrderItemId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.CouponItems)
              .WithMany(p => p.CouponOrderItems)
              .HasForeignKey(p => p.CouponItemsId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.CouponOrderItems)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
