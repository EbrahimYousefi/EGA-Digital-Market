using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class RoleSectionsConfiguration : IEntityTypeConfiguration<RoleSections>
    {
        public void Configure(EntityTypeBuilder<RoleSections> builder)
        {
            builder.ToTable("RoleSections", "setting");

            builder.Property(p => p.Url)
                .IsRequired(true);

            builder
              .HasOne(p => p.Roles)
              .WithMany(p => p.RoleSections)
              .HasForeignKey(p => p.RolesId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
