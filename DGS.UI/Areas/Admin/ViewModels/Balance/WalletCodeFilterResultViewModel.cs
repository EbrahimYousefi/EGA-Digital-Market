using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Balance
{
    public class WalletCodeFilterResultViewModel
    {
        public WalletCodeFilterResultViewModel()
        {
            WalletCodes = new List<WalletCodesViewModel>();
        }

        public bool IsAdmin { get; set; }
        public string Result { get; set; }
        public List<WalletCodesViewModel> WalletCodes { get; set; }
    }
}
