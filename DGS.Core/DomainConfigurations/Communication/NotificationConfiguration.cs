using DGS.Core.DomainModels.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Communication
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notification", "communication");

            builder.Property(p => p.Message)
                .IsRequired(true)
                .HasMaxLength(500);

            builder
                .HasOne(p => p.User)
                .WithMany(p => p.Notifications)
                .HasForeignKey(p => p.From)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(p => p.User)
                .WithMany(p => p.Notifications)
                .HasForeignKey(p => p.To)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
