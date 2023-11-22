using DGS.Core.DomainModels.Balance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Balance
{
    public class WalletProgressHistoryConfiguration : IEntityTypeConfiguration<WalletProgressHistory>
    {
        public void Configure(EntityTypeBuilder<WalletProgressHistory> builder)
        {
            builder.ToTable("WalletProgressHistory", "balance");

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.WalletProgressHistories)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.WalletProgress)
              .WithMany(p => p.WalletProgressHistories)
              .HasForeignKey(p => p.WalletProgressId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
