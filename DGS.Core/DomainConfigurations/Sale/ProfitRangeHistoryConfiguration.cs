using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class ProfitRangeHistoryConfiguration : IEntityTypeConfiguration<ProfitRangeHistory>
    {
        public void Configure(EntityTypeBuilder<ProfitRangeHistory> builder)
        {
            builder.ToTable("ProfitRangeHistory", "sale");

            builder.Property(p => p.Rate)
                .IsRequired(true);

            builder
              .HasOne(p => p.ProfitRange)
              .WithMany(p => p.ProfitRangeHistories)
              .HasForeignKey(p => p.ProfitRangeId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
