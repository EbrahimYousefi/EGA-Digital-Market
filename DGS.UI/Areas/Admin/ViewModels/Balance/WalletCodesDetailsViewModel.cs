using DGS.Core.DomainModels.Balance;
using DGS.Resource.Resource.Admin.Balance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Balance
{
    public class WalletCodesDetailsViewModel
    {
        public WalletCodesDetailsViewModel()
        {
            WalletCodes = new List<WalletCodesViewModel>();
        }

        public Guid WalletId { get; set; }

        [Display(Name = "Code", ResourceType = typeof(BalanceResource))]
        public int WalletNo { get; set; }

        [Display(Name = "Price", ResourceType = typeof(BalanceResource))]
        public float Price { get; set; }

        [Display(Name = "EnableStatus", ResourceType = typeof(BalanceResource))]
        public bool IsApproved { get; set; }

        [Display(Name = "Creator", ResourceType = typeof(BalanceResource))]
        public string UserName { get; set; }

        public bool IsAdmin { get; set; }

        [Display(Name = "CountriesList", ResourceType = typeof(BalanceResource))]
        public string Countries { get; set; }

        public WalletCodeStatus WalletCodeStatus { get; set; }

        public List<WalletCodesViewModel> WalletCodes { get; set; }
    }
}
