using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            builder.ToTable("Tag", "products");

            builder.Property(p => p.EnglishTitle)
              .IsRequired(true)
              .HasMaxLength(500);

            builder.Property(p => p.ArabicTitle)
              .IsRequired(true)
              .HasMaxLength(500);

            builder.Property(p => p.KurdishTitle)
              .IsRequired(true)
              .HasMaxLength(500);
        }
    }
}
