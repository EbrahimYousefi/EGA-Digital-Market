using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class UserEmailConfirmCodeConfiguration : IEntityTypeConfiguration<UserEmailConfirmCode>
    {
        public void Configure(EntityTypeBuilder<UserEmailConfirmCode> builder)
        {
            builder.ToTable("UserEmailConfirmCode", "setting");

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.UserEmailConfirmCodes)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
