using DGS.Core.DomainModels.Sale;
using DGS.UI.Areas.Admin.ViewModels.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class PaymentPurchaseSummaryViewModel
    {
        public PaymentPurchaseSummaryViewModel()
        {
            OrderItemList = new List<GeneralOrderViewModel>();
        }

        public float PaymentAmount { get; set; }
        public Currency PaymentCurrency { get; set; }
        public string PurchaseDate { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentType PaymentType { get; set; }
        public int OrderNo { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public string TransactionId { get; set; }
        public string Email { get; set; }
        public List<GeneralOrderViewModel> OrderItemList { get; set; }
    }
}
