using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Setting
{
    public class ReplyContactConfiguration : IEntityTypeConfiguration<ReplyContact>
    {
        public void Configure(EntityTypeBuilder<ReplyContact> builder)
        {
            builder.ToTable("ReplyContact", "setting");

            builder.Property(p => p.Message)
                .IsRequired(true);

            builder
              .HasOne(p => p.ContactsUs)
              .WithMany(p => p.ReplyContacts)
              .HasForeignKey(p => p.ContactsUsId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
