using DGS.Core.DomainModels.Chat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Chat
{
    public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
    {
        public void Configure(EntityTypeBuilder<Conversation> builder)
        {
            builder.ToTable("Conversation", "chat");

            builder.Property(p => p.Title)
              .IsRequired(true)
              .HasMaxLength(500);

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.Conversations)
              .HasForeignKey(p => p.CreatorId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
             .HasOne(p => p.ProductUser)
             .WithMany(p => p.Conversations)
             .HasForeignKey(p => p.ProductUserId)
             .OnDelete(DeleteBehavior.Restrict)
             .IsRequired(true);

            builder
             .HasOne(p => p.OrderItem)
             .WithMany(p => p.Conversations)
             .HasForeignKey(p => p.OrderItemId)
             .OnDelete(DeleteBehavior.Restrict)
             .IsRequired(true);
        }
    }
}
