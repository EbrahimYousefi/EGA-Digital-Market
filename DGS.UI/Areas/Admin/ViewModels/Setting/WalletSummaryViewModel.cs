using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class WalletSummaryViewModel
    {
        public UserType UserType { get; set; }
        public float Balance { get; set; }
    }
}
