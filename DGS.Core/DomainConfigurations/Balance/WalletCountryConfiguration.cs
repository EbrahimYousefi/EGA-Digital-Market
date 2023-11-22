using DGS.Core.DomainModels.Balance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Balance
{
    public class WalletCountryConfiguration : IEntityTypeConfiguration<WalletCountry>
    {
        public void Configure(EntityTypeBuilder<WalletCountry> builder)
        {
            builder.ToTable("WalletCountry", "balance");

            builder
              .HasOne(p => p.Country)
              .WithMany(p => p.WalletCountries)
              .HasForeignKey(p => p.CountryId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.Wallet)
              .WithMany(p => p.WalletCountries)
              .HasForeignKey(p => p.WalletId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
