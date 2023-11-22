using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductTagConfiguration : IEntityTypeConfiguration<ProductTag>
    {
        public void Configure(EntityTypeBuilder<ProductTag> builder)
        {
            builder.ToTable("ProductTag", "products");

            builder
                .HasOne(p => p.Product)
                .WithMany(p => p.ProductTags)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder
                .HasOne(p => p.Tag)
                .WithMany(p => p.ProductTags)
                .HasForeignKey(p => p.TagId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);
        }
    }
}
