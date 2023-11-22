using Agrin2.Entities;
using DGS.Core.DomainModels.Balance;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class Country : BaseEntity
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string CountryCode { get; set; }
        public string Iso { get; set; }
        public string Iso3 { get; set; }
        public string NumCode { get; set; }

        public virtual ICollection<UserAddress> UserAddresses { get; set; }
        public virtual ICollection<WalletCountry> WalletCountries { get; set; }
        public virtual ICollection<ProductCountry> ProductCountries { get; set; }
    }
}
