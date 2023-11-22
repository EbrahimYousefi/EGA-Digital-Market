using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class WebMoneyPaymentResultViewModel
    {
        public int LMI_PAYMENT_NO { get; set; }
        public string LMI_SYS_INVS_NO { get; set; }
        public string LMI_SYS_TRANS_NO { get; set; }
        public string LMI_PAYMER_NUMBER { get; set; }
        public string LMI_PAYMER_EMAIL { get; set; }
        public string LMI_PAYEE_PURSE { get; set; }
        public float LMI_PAYMENT_AMOUNT { get; set; }
        public string LMI_HASH { get; set; }
        public string LMI_HASH2 { get; set; }
        public DateTime LMI_SYS_TRANS_DATE { get; set; }
    }
}
