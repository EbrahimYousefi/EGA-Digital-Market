using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class ApproveWalletEmailViewModel
    {
        public ApproveWalletEmailViewModel()
        {
            WalletCodesList = new List<string>();
        }

        public string CreatorUserName { get; set; }
        public string AdminUserName { get; set; }
        public string PageLink { get; set; }
        public string WalletNo { get; set; }
        public List<string> WalletCodesList { get; set; }
    }
}
