using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class SupportHubConfiguration : IEntityTypeConfiguration<SupportHub>
    {
        public void Configure(EntityTypeBuilder<SupportHub> builder)
        {
            builder.ToTable("SupportHub", "setting");

            builder.Property(p => p.EnglishTitle)
                .IsRequired(true)
                .HasMaxLength(500);

            builder.Property(p => p.Code)
                .IsRequired(true);

            builder.Property(p => p.ArabicTitle)
              .IsRequired(true)
              .HasMaxLength(500);

            builder.Property(p => p.KurdishTitle)
              .IsRequired(true)
              .HasMaxLength(500);

            builder
                .HasOne(p => p.supportHub)
                .WithMany(p => p.SupportHubs)
                .HasForeignKey(p => p.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
