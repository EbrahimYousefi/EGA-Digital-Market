using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductPaymentMethodConfiguration : IEntityTypeConfiguration<ProductPaymentMethod>
    {
        public void Configure(EntityTypeBuilder<ProductPaymentMethod> builder)
        {
            builder.ToTable("ProductPaymentMethod", "products");

            builder
                .HasOne(p => p.Product)
                .WithMany(p => p.ProductPaymentMethods)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(p => p.PaymentMethod)
                .WithMany(p => p.ProductPaymentMethods)
                .HasForeignKey(p => p.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
