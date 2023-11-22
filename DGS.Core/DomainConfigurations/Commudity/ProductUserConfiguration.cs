using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductUserConfiguration : IEntityTypeConfiguration<ProductUser>
    {
        public void Configure(EntityTypeBuilder<ProductUser> builder)
        {
            builder.ToTable("ProductUser", "products");

            builder.Property(p => p.Title)
                .IsRequired(true)
                .HasMaxLength(100);

            builder.Property(p => new { p.EnglishDescription,p.KurdishDescription,p.ArabicDescription})
                .IsRequired(true)
                .HasMaxLength(500);

            builder
                .HasOne(p => p.User)
                .WithMany(p => p.ProductUsers)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder
                .HasOne(p => p.Product)
                .WithMany(p => p.ProductUsers)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder
                .HasOne(p => p.ProfitRange)
                .WithMany(p => p.ProductUsers)
                .HasForeignKey(p => p.ProfitRangeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);
        }
    }
}
