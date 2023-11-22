using DGS.Core.DomainModels.Balance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Balance
{
    public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            builder.ToTable("Wallet", "balance");

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.Wallets)
              .HasForeignKey(p => p.CreatorId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
