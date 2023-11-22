using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class WithdrawalHistoryConfiguration : IEntityTypeConfiguration<WithdrawalHistory>
    {
        public void Configure(EntityTypeBuilder<WithdrawalHistory> builder)
        {
            builder.ToTable("WithdrawalHistory", "sale");

            builder.Property(p => p.PaymentMethodNumber)
                .IsRequired(true);

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.WithdrawalHistories)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.OrderItem)
              .WithMany(p => p.WithdrawalHistories)
              .HasForeignKey(p => p.OrderItemId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.WithdrawalPaymentTypes)
              .WithMany(p => p.WithdrawalHistories)
              .HasForeignKey(p => p.WithdrawalPaymentTypesId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
