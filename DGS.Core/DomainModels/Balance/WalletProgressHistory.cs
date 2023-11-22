using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Balance
{
    public class WalletProgressHistory : BaseEntity
    {
        public Guid WalletProgressId { get; set; }
        public Guid UserId { get; set; }
        public WalletProgressType WalletProgressType { get; set; }

        public virtual User User { get; set; }
        public virtual WalletProgress WalletProgress { get; set; }
    }
}
