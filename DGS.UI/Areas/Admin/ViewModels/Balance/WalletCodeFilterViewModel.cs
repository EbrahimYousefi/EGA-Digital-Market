using DGS.Core.DomainModels.Balance;
using DGS.Resource.Resource.Admin.Balance;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Balance
{
    public class WalletCodeFilterViewModel
    {
        [Display(Name = "WalletSingleCode", ResourceType = typeof(BalanceResource))]
        public string WalletCode { get; set; }

        [Display(Name = "Creator", ResourceType = typeof(BalanceResource))]
        public string UserName { get; set; }

        [Display(Name = "Code", ResourceType = typeof(BalanceResource))]
        public int? WalletNo { get; set; }

        [Display(Name = "CreateDate", ResourceType = typeof(BalanceResource))]
        public DateTime? CreateDate { get; set; }

        [Display(Name = "EnableStatus", ResourceType = typeof(BalanceResource))]
        public WalletCodeStatus? WalletCodeStatus { get; set; }
        public IEnumerable<SelectListItem> WalletCodeStatusList { get; set; }

        [Display(Name = "Price", ResourceType = typeof(BalanceResource))]
        public int? Price { get; set; }
    }
}
