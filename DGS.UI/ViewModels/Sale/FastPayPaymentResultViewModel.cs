using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class FastPayPaymentResultViewModel
    {
        public string code { get; set; }
        public FastPayPaymentResultDataViewModel data { get; set; }
    }

    public class FastPayPaymentValidatingViewModel
    {
        public string code { get; set; }
        public FastPayPaymentValidatingDataViewModel data { get; set; }
    }

    public class FastPayPaymentResultDataViewModel
    {
        public string redirect_uri { get; set; }
    }

    public class FastPayPaymentValidatingDataViewModel
    {
        public string gw_merchant_id { get; set; }
        public string merchant_order_id { get; set; }
        public string status { get; set; }
    }

    public class FastPayPaymentIPNViewModel
    {
        public string gw_transaction_id { get; set; }
        public string merchant_order_id { get; set; }
        public string status { get; set; }
    }
}
