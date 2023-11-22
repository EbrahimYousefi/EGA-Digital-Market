using DGS.Core.DomainModels.Blogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Blogs
{
    public class NewsConfiguration : IEntityTypeConfiguration<News>
    {
        public void Configure(EntityTypeBuilder<News> builder)
        {
            builder.ToTable("News", "blogs");

            builder.Property(p => p.Title)
                .IsRequired(true)
                .HasMaxLength(200);

            builder.Property(p => p.Message)
             .IsRequired(true)
             .HasMaxLength(500);

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.News)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
