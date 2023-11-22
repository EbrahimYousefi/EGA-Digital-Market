using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Balance;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Balance
{
    public class WalletHistoryViewModelList : BaseViewModel
    {
        [Display(Name = "WalletSingleCode", ResourceType = typeof(BalanceResource))]
        public string WalletCodesWalletCode { get; set; }

        [Display(Name = "Price", ResourceType = typeof(BalanceResource))]
        public float WalletCodesWalletPrice { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(BalanceResource))]
        public Currency Currency { get; set; }

        [Display(Name = "UserEmail", ResourceType = typeof(BalanceResource))]
        public string UserEmail { get; set; }

        [Display(Name = "RedeemingDate", ResourceType = typeof(BalanceResource))]
        public DateTime CreatedDate { get; set; }
    }
}
