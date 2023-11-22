using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payment", "sale");

            builder
              .HasOne(p => p.Order)
              .WithMany(p => p.Payments)
              .HasForeignKey(p => p.OrderId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
