using DGS.Core.DomainModels.Commudity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainConfigurations.Commudity
{
    public class ProductCountryConfiguration : IEntityTypeConfiguration<ProductCountry>
    {
        public void Configure(EntityTypeBuilder<ProductCountry> builder)
        {
            builder.ToTable("ProductCountry", "products");

            builder
               .HasOne(p => p.Country)
               .WithMany(p => p.ProductCountries)
               .HasForeignKey(p => p.CountryId)
               .OnDelete(DeleteBehavior.Restrict)
               .IsRequired(true);

            builder
               .HasOne(p => p.Product)
               .WithMany(p => p.ProductCountries)
               .HasForeignKey(p => p.ProductId)
               .OnDelete(DeleteBehavior.Restrict)
               .IsRequired(true);

        }
    }
}
