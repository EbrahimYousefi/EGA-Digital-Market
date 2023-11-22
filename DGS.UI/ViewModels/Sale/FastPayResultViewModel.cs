using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class FastPayResultViewModel
    {
        public string transaction_id { get; set; }
        public string order_id { get; set; }
        public string bill_amount { get; set; }
        public string customer_account_no { get; set; }
        public string status { get; set; }
        public DateTime received_at { get; set; }
    }
}
