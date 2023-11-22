using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class ContactsUsConfiguration : IEntityTypeConfiguration<ContactsUs>
    {
        public void Configure(EntityTypeBuilder<ContactsUs> builder)
        {
            builder.ToTable("ContactsUs", "setting");

            builder.Property(p => new { p.Email, p.Subject })
                .IsRequired(true);

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.ContactsUs)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
