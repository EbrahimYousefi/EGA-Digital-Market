using Agrin2.Entities;
using DGS.Core.DomainConfigurations.Balance;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DGS.Core.DomainModels.Balance
{
    public class Wallet : BaseEntity
    {
        public int Code { get; set; }
        public float Price { get; set; }
        public bool IsApproved { get; set; }

        [ForeignKey("User")]
        public Guid CreatorId { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<WalletCountry> WalletCountries { get; set; }
        public virtual ICollection<WalletProgress> WalletProgresses { get; set; }
        public virtual ICollection<WalletCodes> WalletCodes { get; set; }
    }
}
