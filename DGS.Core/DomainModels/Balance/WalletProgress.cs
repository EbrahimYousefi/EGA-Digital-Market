using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Balance
{
    public class WalletProgress : BaseEntity
    {
        public Guid WalletId { get; set; }
        public WalletProgressType WalletProgressType { get; set; }
        public ProgressType ProgressType { get; set; }

        public virtual Wallet Wallet { get; set; }
        public virtual ICollection<WalletProgressHistory> WalletProgressHistories { get; set; }
    }

    public enum WalletProgressType
    {
        Waiting,
        Rejected,
        Accepted
    }

    public enum ProgressType
    {
        Enable,
        Disable
    }
}
