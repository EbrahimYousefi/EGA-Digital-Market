using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Balance
{
    public class WalletUserAccount : BaseEntity
    {
        public float CurrentAmount { get; set; }
        public Guid UserId { get; set; }

        public virtual User User { get; set; }
    }
}
