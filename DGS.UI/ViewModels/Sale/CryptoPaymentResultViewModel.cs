using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class CryptoPaymentResultViewModel
    {
        public string error { get; set; }
        public CryptoPaymentDetailsResultViewModel result { get; set; }
    }

    public class CryptoPaymentDetailsResultViewModel
    {
        public string txn_id { get; set; }
        public string checkout_url { get; set; }
    }

    public class CryptoPaymentIPNResultViewModel
    {
        public string amount1 { get; set; }
        public string amount2 { get; set; }
        public string buyer_name { get; set; }
        public string currency1 { get; set; }
        public string currency2 { get; set; }
        public string email { get; set; }
        public string fee { get; set; }
        public string invoice { get; set; }
        public string ipn_id { get; set; }
        public string ipn_mode { get; set; }
        public string ipn_type { get; set; }
        public string ipn_version { get; set; }
        public string merchant { get; set; }
        public string net { get; set; }
        public string received_amount { get; set; }
        public string received_confirms { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string txn_id { get; set; }
    }
}