using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class WithdrawalConfiguration : IEntityTypeConfiguration<Withdrawal>
    {
        public void Configure(EntityTypeBuilder<Withdrawal> builder)
        {
            builder.ToTable("Withdrawal", "sale");

            builder.Property(p => p.WithdrawalTime)
                .IsRequired(true);

            builder
              .HasOne(p => p.Product)
              .WithMany(p => p.Withdrawals)
              .HasForeignKey(p => p.ProductId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.Category)
              .WithMany(p => p.Withdrawals)
              .HasForeignKey(p => p.CategoryId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
