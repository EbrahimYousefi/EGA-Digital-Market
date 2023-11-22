using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class YoutubeLinkConfiguration : IEntityTypeConfiguration<YoutubeLink>
    {
        public void Configure(EntityTypeBuilder<YoutubeLink> builder)
        {
            builder.ToTable("YoutubeLink", "blogs");

            builder.Property(p => p.Link)
                .IsRequired(true)
                .HasMaxLength(200);
        }
    }
}
