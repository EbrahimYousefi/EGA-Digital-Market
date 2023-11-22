using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class ZainCashPaymentResultViewModel
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public int OrderNo { get; set; }
        public string TransactionId { get; set; }
    }
}
