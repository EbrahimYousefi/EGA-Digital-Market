using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
   public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("Permission", "setting");

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.Permissions)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.Roles)
              .WithMany(p => p.Permissions)
              .HasForeignKey(p => p.RoleId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
