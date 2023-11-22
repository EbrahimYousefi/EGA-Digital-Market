using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class PaymentTokenConfiguration : IEntityTypeConfiguration<PaymentToken>
    {
        public void Configure(EntityTypeBuilder<PaymentToken> builder)
        {
            builder.ToTable("PaymentToken", "sale");

            builder.Property(p => new { p.Token, p.IsUsed })
                .IsRequired(true);
        }
    }
}
