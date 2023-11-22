using DGS.Core.DomainModels.Balance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Balance
{
    public class WalletAssignConfiguration : IEntityTypeConfiguration<WalletAssign>
    {
        public void Configure(EntityTypeBuilder<WalletAssign> builder)
        {
            builder.ToTable("WalletAssign", "balance");

            builder
              .HasOne(p => p.User)
              .WithMany(p => p.WalletAssigns)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);

            builder
              .HasOne(p => p.WalletCodes)
              .WithMany(p => p.WalletAssigns)
              .HasForeignKey(p => p.WalletCodesId)
              .OnDelete(DeleteBehavior.Restrict)
              .IsRequired(true);
        }
    }
}
