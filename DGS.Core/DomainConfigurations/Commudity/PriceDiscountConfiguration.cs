using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class PriceDiscountConfiguration : IEntityTypeConfiguration<PriceDiscount>
    {
        public void Configure(EntityTypeBuilder<PriceDiscount> builder)
        {
            builder.ToTable("PriceDiscount", "products");

            builder.Property(p => p.FromDate)
                .IsRequired(true);

            builder.Property(p => p.Rate)
                .IsRequired(true);

            builder
                .HasOne(p => p.ProductUser)
                .WithMany(p => p.PriceDiscounts)
                .HasForeignKey(p => p.ProductUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);
        }
    }
}
