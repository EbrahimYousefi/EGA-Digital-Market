using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class WebMoneyMerchantResponseViewModel
    {
        public string transtoken { get; set; }
        public int retval { get; set; }
        public string codepage { get; set; }
        public string validityperiodinhours { get; set; }
        public string retdesc { get; set; }
    }

    public class WebMoneyMerchantFinalViewModel
    {
        public string LMI_FAILREQUEST { get; set; }
        public string LMI_PAYMENT_NO { get; set; }
        public string LMI_MODE { get; set; }
        public string LMI_ERR { get; set; }
        public string LMI_PAYMENT_DESC { get; set; }
        public float LMI_PAYMENT_AMOUNT { get; set; }
    }
}
