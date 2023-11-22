using DGS.Core.DomainModels.Blogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Blogs
{
    public class TagsConfiguration : IEntityTypeConfiguration<Tags>
    {
        public void Configure(EntityTypeBuilder<Tags> builder)
        {
            builder.ToTable("Tags", "blogs");

            builder.Property(p => new { p.ArabicTitle, p.EnglishTitle, p.KurdishTitle })
                .IsRequired(true)
                .HasMaxLength(200);
        }
    }
}
