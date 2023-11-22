using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductUserBlackListConfiguration : IEntityTypeConfiguration<ProductUserBlackList>
    {
        public void Configure(EntityTypeBuilder<ProductUserBlackList> builder)
        {
            builder.ToTable("ProductUserBlackList", "products");

            builder
                .HasOne(p => p.User)
                .WithMany(p => p.ProductUserBlackLists)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder
                .HasOne(p => p.User)
                .WithMany(p => p.ProductUserBlackLists)
                .HasForeignKey(p => p.SellerId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);
        }
    }
}
