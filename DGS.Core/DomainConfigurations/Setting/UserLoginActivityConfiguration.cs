using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class UserLoginActivityConfiguration : IEntityTypeConfiguration<UserLoginActivity>
    {
        public void Configure(EntityTypeBuilder<UserLoginActivity> builder)
    {
        builder.ToTable("UserLoginActivity", "setting");

        builder.Property(p => new { p.Ip, p.EnterDate })
            .IsRequired(true);

        builder
          .HasOne(p => p.User)
          .WithMany(p => p.UserLoginActivities)
          .HasForeignKey(p => p.UserId)
          .OnDelete(DeleteBehavior.Restrict)
          .IsRequired(true);
    }
}
}
