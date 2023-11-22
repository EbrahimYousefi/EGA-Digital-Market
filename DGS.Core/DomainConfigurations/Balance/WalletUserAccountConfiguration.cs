using DGS.Core.DomainModels.Balance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Balance
{
    public class WalletUserAccountConfiguration : IEntityTypeConfiguration<WalletUserAccount>
    {
        public void Configure(EntityTypeBuilder<WalletUserAccount> builder)
        {
            builder.ToTable("WalletUserAccount", "balance");

            builder
              .HasOne(p => p.User)
              .WithOne(p => p.WalletUserAccount)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
