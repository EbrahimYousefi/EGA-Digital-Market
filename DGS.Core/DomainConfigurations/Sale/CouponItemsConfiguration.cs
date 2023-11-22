using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class CouponItemsConfiguration : IEntityTypeConfiguration<CouponItems>
    {
        public void Configure(EntityTypeBuilder<CouponItems> builder)
        {
            builder.ToTable("CouponItems", "sale");

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.CouponItems)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.ProductUser)
              .WithMany(p => p.CouponItems)
              .HasForeignKey(p => p.ProductUserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.Coupon)
              .WithMany(p => p.CouponItems)
              .HasForeignKey(p => p.CouponId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.Category)
              .WithMany(p => p.CouponItems)
              .HasForeignKey(p => p.CategoryId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
