using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class WithdrawalConfirmEmailViewModel
    {
        public WithdrawalConfirmEmailViewModel()
        {
            OrderItemList = new List<WithdrawalConfirmOrderEmailViewModel>();
        }

        public int WithdrawalNo { get; set; }
        public DateTime Date { get; set; }
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        public float Amount { get; set; }
        public float WithdrawalCost { get; set; }
        public float WithdrawalCostAmount { get; set; }
        public float WithdrawalCostExchangeRate { get; set; }
        public float Total { get; set; }
        public string PaymentMethodNumber { get; set; }
        public Currency Currency { get; set; }
        public string RequestType { get; set; }
        public string TransactionId { get; set; }
        public string WithdrawalPaymentTypesTitle { get; set; }
        public List<WithdrawalConfirmOrderEmailViewModel> OrderItemList { get; set; }
    }
}
