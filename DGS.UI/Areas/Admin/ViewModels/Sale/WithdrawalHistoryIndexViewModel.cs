using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class WithdrawalHistoryIndexViewModel
    {
        public Guid? SellerId { get; set; }
        public WithdrawalStatus? WithdrawalStatus { get; set; }
    }
}
