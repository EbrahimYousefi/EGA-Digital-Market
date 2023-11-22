using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Balance
{
    public class WalletCodes : BaseEntity
    {
        public Guid WalletId { get; set; }
        public string WalletCode { get; set; }
        public bool IsRedeemed { get; set; }
        public bool IsDisabled { get; set; }
        public WalletCodeStatus WalletCodeStatus { get; set; }

        public virtual Wallet Wallet { get; set; }
        public virtual ICollection<WalletAssign> WalletAssigns { get; set; }
    }

    public enum WalletCodeStatus
    {
        [Display(Name = "Waiting for approval")]
        WaitingAdminApproval,

        [Display(Name = "Waiting for blocking")]
        WaitingAdminDisable,

        [Display(Name = "Approved")]
        Approved,

        [Display(Name = "Blocked")]
        Disabled,

        [Display(Name = "Redeemed")]
        Redeemed,
    }
}
