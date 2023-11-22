using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductKeyConfiguration : IEntityTypeConfiguration<ProductKey>
    {
        public void Configure(EntityTypeBuilder<ProductKey> builder)
        {
            builder.ToTable("ProductKey", "products");

            builder.Property(p => p.Key)
                .IsRequired(true);

            builder
                .HasOne(p => p.ProductUser)
                .WithMany(p => p.ProductKeys)
                .HasForeignKey(p => p.ProductUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);
        }
    }
}
