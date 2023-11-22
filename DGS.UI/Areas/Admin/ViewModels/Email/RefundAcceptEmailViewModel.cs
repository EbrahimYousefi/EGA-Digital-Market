using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class RefundAcceptEmailViewModel
    {
        public RefundAcceptEmailViewModel()
        {
            OrderRefund = new PurchaseHistoryOrderEmailViewModel();
        }

        public string RefundHistoryPageLink { get; set; }
        public int OrderItemNo { get; set; }
        public DateTime Date { get; set; }
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        public PaymentType PaymentType { get; set; }
        public Currency Currency { get; set; }
        public string PaymentMethodNumber { get; set; }
        public float Total { get; set; }
        public PurchaseHistoryOrderEmailViewModel OrderRefund { get; set; }
    }
}
