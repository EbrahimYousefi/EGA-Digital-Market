using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class MugglePayPaymentResultViewModel
    {
        public string order_id { get; set; }
        public string merchant_order_id { get; set; }
        public string status { get; set; }
        public string price_amount { get; set; }
        public string price_currency { get; set; }
        public string token { get; set; }
    }

    public class MugglePayPaymentCallbackviewModel
    {
        public int status { get; set; }
    }
}
