using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Balance;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Balance
{
    public class WalletCodeLogViewModel
    {
        [Display(Name = "WalletSingleCode", ResourceType = typeof(BalanceResource))]
        public string WalletCode { get; set; }

        [Display(Name = "Email", ResourceType = typeof(BalanceResource))]
        public string Email { get; set; }

        [Display(Name = "UserName", ResourceType = typeof(BalanceResource))]
        public string UserName { get; set; }

        [Display(Name = "BeforeBalance", ResourceType = typeof(BalanceResource))]
        public float BeforeBalance { get; set; }

        public string Ip { get; set; }

        [Display(Name = "CurrentBalance", ResourceType = typeof(BalanceResource))]
        public float CurrentBalance { get; set; }

        [Display(Name = "Price", ResourceType = typeof(BalanceResource))]
        public float Price { get; set; }

        [Display(Name = "AfterBalance", ResourceType = typeof(BalanceResource))]
        public float AfterBalance { get; set; }

        [Display(Name = "RedeemingDate", ResourceType = typeof(BalanceResource))]
        public DateTime RedeemingDate { get; set; }
        public Guid UserId { get; set; }
        public Guid WalletCodesId { get; set; }
        public UserType UserType { get; set; }
    }
}
