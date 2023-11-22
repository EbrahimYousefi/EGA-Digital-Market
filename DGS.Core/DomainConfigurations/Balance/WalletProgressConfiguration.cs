using DGS.Core.DomainModels.Balance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Balance
{
    public class WalletProgressConfiguration : IEntityTypeConfiguration<WalletProgress>
    {
        public void Configure(EntityTypeBuilder<WalletProgress> builder)
        {
            builder.ToTable("WalletProgress", "balance");

            builder
              .HasOne(p => p.Wallet)
              .WithMany(p => p.WalletProgresses)
              .HasForeignKey(p => p.WalletId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
