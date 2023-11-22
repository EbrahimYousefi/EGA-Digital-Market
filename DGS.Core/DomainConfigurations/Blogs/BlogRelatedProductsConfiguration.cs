using DGS.Core.DomainModels.Blogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Blogs
{
    public class BlogRelatedProductsConfiguration : IEntityTypeConfiguration<BlogRelatedProducts>
    {
        public void Configure(EntityTypeBuilder<BlogRelatedProducts> builder)
        {
            builder.ToTable("BlogRelatedProducts", "blogs");

            builder
              .HasOne(p => p.Blog)
              .WithMany(p => p.BlogRelatedProducts)
              .HasForeignKey(p => p.BlogId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.Product)
              .WithMany(p => p.BlogRelatedProducts)
              .HasForeignKey(p => p.ProductId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
