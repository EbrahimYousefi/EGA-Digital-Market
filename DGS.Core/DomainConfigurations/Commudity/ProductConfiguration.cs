using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Product", "products");

            builder.Property(p => new { p.ArabicTitle, p.EnglishTitle, p.KurdishTitle })
                .IsRequired(true)
                .HasMaxLength(200);

            builder.Property(p => new { p.ArabicDescription, p.EnglishDescription, p.KurdishDescription })
             .IsRequired(true)
             .HasMaxLength(500);

            builder
                .HasOne(p => p.User)
                .WithMany(p => p.Products)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
