using DGS.Core.DomainModels.Chat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Chat
{
    public class ConversationDetailConfiguration : IEntityTypeConfiguration<ConversationDetail>
    {
        public void Configure(EntityTypeBuilder<ConversationDetail> builder)
        {
            builder.ToTable("ConversationDetail", "chat");

            builder.Property(p => p.Description)
                .IsRequired(true)
                .HasMaxLength(1000);

            builder
                .HasOne(p => p.User)
                .WithMany(p => p.ConversationDetails)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder
                .HasOne(p => p.Conversation)
                .WithMany(p => p.ConversationDetails)
                .HasForeignKey(p => p.ConversationId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);
        }
    }
}
