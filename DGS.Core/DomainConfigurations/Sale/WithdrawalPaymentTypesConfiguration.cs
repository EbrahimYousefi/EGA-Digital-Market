using DGS.Core.DomainModels.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Sale
{
    public class WithdrawalPaymentTypesConfiguration : IEntityTypeConfiguration<WithdrawalPaymentTypes>
    {
        public void Configure(EntityTypeBuilder<WithdrawalPaymentTypes> builder)
        {
            builder.ToTable("WithdrawalPaymentTypes", "sale");

            builder.Property(p => p.Title)
                .IsRequired(true);
        }
    }
}
