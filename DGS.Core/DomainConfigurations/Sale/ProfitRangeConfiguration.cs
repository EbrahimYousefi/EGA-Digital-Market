using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class ProfitRangeConfiguration : IEntityTypeConfiguration<ProfitRange>
    {
        public void Configure(EntityTypeBuilder<ProfitRange> builder)
        {
            builder.ToTable("ProfitRange", "sale");

            builder
              .HasOne(p => p.Category)
              .WithMany(p => p.ProfitRanges)
              .HasForeignKey(p => p.CategoryId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.Product)
              .WithMany(p => p.ProfitRanges)
              .HasForeignKey(p => p.ProductId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
