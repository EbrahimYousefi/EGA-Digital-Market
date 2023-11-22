using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class UpdateWaitingPaymentViewModel
    {
        public string Status { get; set; }
        public HttpStatusCode StatusCode { get; set; }
    }
}
