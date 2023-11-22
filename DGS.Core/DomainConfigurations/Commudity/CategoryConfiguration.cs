using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Category", "products");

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
                .HasOne(p => p.category)
                .WithMany(p => p.Categories)
                .HasForeignKey(p => p.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
