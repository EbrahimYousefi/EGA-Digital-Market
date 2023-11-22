using DGS.Core.DomainModels.Blogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Blogs
{
    public class BlogConfiguration : IEntityTypeConfiguration<Blog>
    {
        public void Configure(EntityTypeBuilder<Blog> builder)
        {
            builder.ToTable("Blog", "blogs");

            builder.Property(p => new { p.ArabicTitle, p.EnglishTitle, p.KurdishTitle })
                .IsRequired(true)
                .HasMaxLength(200);

            builder.Property(p => new { p.ArabicDescription, p.EnglishDescription, p.KurdishDescription })
             .IsRequired(true)
             .HasMaxLength(500);

            builder.Property(p => new { p.ArabicShortDescription, p.EnglishShortDescription, p.KurdishShortDescription })
             .IsRequired(true)
             .HasMaxLength(500);

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.Blogs)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
