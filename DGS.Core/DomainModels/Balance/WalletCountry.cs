using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Balance
{
    public class WalletCountry : BaseEntity
    {
        public Guid CountryId { get; set; }
        public Guid WalletId { get; set; }

        public virtual Country Country { get; set; }
        public virtual Wallet Wallet { get; set; }
    }
}
