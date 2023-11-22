using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class WithdrawalCostConfiguration : IEntityTypeConfiguration<WithdrawalCost>
    {
        public void Configure(EntityTypeBuilder<WithdrawalCost> builder)
        {
            builder.ToTable("WithdrawalCost", "sale");

            builder.Property(p => new { p.ExchangeRate, p.Amount, p.Currency })
                .IsRequired(true);

            builder
              .HasOne(p => p.WithdrawalPaymentTypes)
              .WithMany(p => p.WithdrawalCosts)
              .HasForeignKey(p => p.WithdrawalPaymentTypesId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
