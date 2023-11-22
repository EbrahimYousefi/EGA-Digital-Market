using DGS.Core.DomainModels.Balance;
using DGS.Resource.Resource.Admin.Balance;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Balance
{
    public class WalletCodesViewModel : BaseViewModel
    {
        public Guid WalletId { get; set; }
        public string WalletCode { get; set; }
        public bool IsRedeemed { get; set; }
        public bool IsDisabled { get; set; }
        public WalletCodeStatus WalletCodeStatus { get; set; }
    }
}
