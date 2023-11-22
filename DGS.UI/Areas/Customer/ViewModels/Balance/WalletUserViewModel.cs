using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Balance
{
    public class WalletUserViewModel : BaseViewModel
    {
        public float CurrentAmount { get; set; }
        public Guid UserId { get; set; }
        public bool InIndex { get; set; }
    }
}
