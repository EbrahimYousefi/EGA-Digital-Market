using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductUserPriceHistoryConfiguration : IEntityTypeConfiguration<ProductUserPriceHistory>
    {
        public void Configure(EntityTypeBuilder<ProductUserPriceHistory> builder)
        {
            builder.ToTable("ProductUserPriceHistory", "products");

            builder
                .HasOne(p => p.ProductUser)
                .WithMany(p => p.ProductUserPriceHistories)
                .HasForeignKey(p => p.ProductUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
