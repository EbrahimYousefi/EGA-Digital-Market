using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("User", "setting");

            builder.Property(p => new { p.UserName, p.Password, p.Email, p.Mobile })
                .IsRequired(true);
        }
    }
}
