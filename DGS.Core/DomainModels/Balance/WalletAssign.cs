using Agrin2.Entities;
using DGS.Core.DomainModels.Balance;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Balance
{
    public class WalletAssign : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid WalletCodesId { get; set; }
        public string Ip { get; set; }

        public virtual User User { get; set; }
        public virtual WalletCodes WalletCodes { get; set; }
    }
}
