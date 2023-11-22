using DGS.Core.DomainModels.Blogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Blogs
{
    public class BlogTagsConfiguration : IEntityTypeConfiguration<BlogTags>
    {
        public void Configure(EntityTypeBuilder<BlogTags> builder)
        {
            builder.ToTable("BlogTags", "blogs");

            builder
              .HasOne(p => p.Blog)
              .WithMany(p => p.BlogTags)
              .HasForeignKey(p => p.BlogId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
             .HasOne(p => p.Tags)
             .WithMany(p => p.BlogTags)
             .HasForeignKey(p => p.TagsId)
             .OnDelete(DeleteBehavior.Restrict)
             .IsRequired(true);
        }
    }
}
