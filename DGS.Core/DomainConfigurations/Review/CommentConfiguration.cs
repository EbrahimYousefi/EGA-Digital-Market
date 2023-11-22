using DGS.Core.DomainModels.Review;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Review
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable("Comment", "review");

            builder.Property(p => p.Description)
                .IsRequired(true)
                .HasMaxLength(500);

            builder.Property(p => new { p.Date, p.CommentTypes })
                .IsRequired(true);

            builder
                .HasOne(p => p.User)
                .WithMany(p => p.Comments)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder
                .HasOne(p => p.ProductUser)
                .WithMany(p => p.Comments)
                .HasForeignKey(p => p.ProductUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder
                .HasOne(p => p.OrderItem)
                .WithMany(p => p.Comments)
                .HasForeignKey(p => p.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder
                .HasOne(p => p.comment)
                .WithMany(p => p.Comments)
                .HasForeignKey(p => p.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
