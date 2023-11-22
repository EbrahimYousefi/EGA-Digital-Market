using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class QIPaymentResultViewModel
    {
        public bool success { get; set; }
        public string message { get; set; }
        public QIPaymentAuthorizationData data { get; set; }
    }

    public class QIPaymentAuthorizationData
    {
        public string link { get; set; }
        public string token { get; set; }
        public string orderId { get; set; }
        public string transactionId { get; set; }
        public string responseExplanation { get; set; }
        public string QIGatewayResponse { get; set; }
        public float amount { get; set; }
        public string currency { get; set; }
    }

    public class QISuccessResultViewModel
    {
        public string token { get; set; }
        public string CartID { get; set; }
        public string auth_status { get; set; }
    }
}
