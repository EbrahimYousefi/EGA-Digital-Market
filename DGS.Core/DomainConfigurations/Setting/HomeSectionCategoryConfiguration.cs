using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class HomeSectionCategoryConfiguration : IEntityTypeConfiguration<HomeSectionCategory>
    {
        public void Configure(EntityTypeBuilder<HomeSectionCategory> builder)
        {
            builder.ToTable("HomeSectionCategory", "setting");

            builder
               .HasOne(p => p.Category)
               .WithMany(p => p.HomeSectionCategories)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict)
               .IsRequired(true);

            builder
               .HasOne(p => p.HomeSection)
               .WithMany(p => p.HomeSectionCategories)
               .HasForeignKey(p => p.HomeSectionId)
               .OnDelete(DeleteBehavior.Restrict)
               .IsRequired(true);
        }
    }
}
