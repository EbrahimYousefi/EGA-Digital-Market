using DGS.Core.DomainModels.Balance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Balance
{
    public class WalletCodesConfiguration : IEntityTypeConfiguration<WalletCodes>
    {
        public void Configure(EntityTypeBuilder<WalletCodes> builder)
        {
            builder.ToTable("WalletCodes", "balance");

            builder
              .HasOne(p => p.Wallet)
              .WithMany(p => p.WalletCodes)
              .HasForeignKey(p => p.WalletId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
