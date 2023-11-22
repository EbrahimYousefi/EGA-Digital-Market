using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class YanaInquiryRequestViewModel
    {
        public string TID { get; set; }
        public string MID { get; set; }
        public string AcquirerID { get; set; }
        public string Serial { get; set; }
        public string OriginalTransactionID { get; set; }
        public string SecureHash { get; set; }

    }
}
