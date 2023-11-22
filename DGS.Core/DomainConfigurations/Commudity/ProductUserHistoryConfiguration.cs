using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductUserHistoryConfiguration : IEntityTypeConfiguration<ProductUserHistory>
    {
        public void Configure(EntityTypeBuilder<ProductUserHistory> builder)
        {
            builder.ToTable("ProductUserHistory", "products");

            builder
                .HasOne(p => p.ProductUser)
                .WithMany(p => p.ProductUserHistories)
                .HasForeignKey(p => p.ProductUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
