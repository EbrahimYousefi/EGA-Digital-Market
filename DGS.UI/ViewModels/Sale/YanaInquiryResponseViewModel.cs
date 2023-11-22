using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class YanaInquiryResponseViewModel
    {
        public string TID { get; set; }
        public string MID { get; set; }
        public string Serial { get; set; }
        public string OriginalTransactionID { get; set; }
        public string SecureHash { get; set; }
        public string Stan { get; set; }
        public string IssuerStan { get; set; }
        public string TranDateTime { get; set; }
        public string RRN { get; set; }
        public string ResponseCode { get; set; }
        public string AuthResponseCode { get; set; }
        public string Status { get; set; }
        public string StatusMessage { get; set; }
        public string PaymentReference { get; set; }
    }
}
